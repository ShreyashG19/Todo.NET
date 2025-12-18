"use client";

import type React from "react";

import { useEffect, useState } from "react";
import { Button } from "./ui/button";
import { Card, CardContent, CardHeader } from "./ui/card";
import { Checkbox } from "./ui/checkbox";
import { Input } from "./ui/input";
import { todoApi } from "../lib/api";
import { useToast } from "../hooks/use-toast";
import { CheckCircle2, LogOut, Plus, Trash2, Loader2 } from "lucide-react";

interface Todo {
    todoId: string;
    userId: string;
    todoContent: string;
    completed?: boolean;
}

interface TodoListProps {
    onLogout: () => void;
}

export function TodoList({ onLogout }: TodoListProps) {
    const [todos, setTodos] = useState<Todo[]>([]);
    const [newTodo, setNewTodo] = useState("");
    const [isLoading, setIsLoading] = useState(false);
    const [isFetching, setIsFetching] = useState(true);
    const { toast } = useToast();

    const fetchTodos = async () => {
        try {
            const response = await todoApi.getTodos();
            setTodos(response.data.todos);
        } catch (error: any) {
            toast({
                variant: "destructive",
                title: "Failed to fetch todos",
                description:
                    error.response?.data?.message || "Please try again.",
            });
            if (error.response?.status === 401) {
                onLogout();
            }
        } finally {
            setIsFetching(false);
        }
    };

    useEffect(() => {
        fetchTodos();
    }, []);

    const handleAddTodo = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!newTodo.trim()) return;

        setIsLoading(true);
        try {
            await todoApi.createTodo({ todoContent: newTodo });
            setNewTodo("");
            await fetchTodos();
            toast({
                title: "Todo added",
                description: "Your todo has been created successfully.",
            });
        } catch (error: any) {
            toast({
                variant: "destructive",
                title: "Failed to add todo",
                description:
                    error.response?.data?.message || "Please try again.",
            });
        } finally {
            setIsLoading(false);
        }
    };

    const handleToggleTodo = async (todoId: string) => {
        try {
            await todoApi.toggleTodo(todoId);
            await fetchTodos();
        } catch (error: any) {
            toast({
                variant: "destructive",
                title: "Failed to update todo",
                description:
                    error.response?.data?.message || "Please try again.",
            });
        }
    };

    const handleDeleteTodo = async (todoId: string) => {
        try {
            await todoApi.deleteTodo(todoId);
            await fetchTodos();
            toast({
                title: "Todo deleted",
                description: "Your todo has been removed.",
            });
        } catch (error: any) {
            toast({
                variant: "destructive",
                title: "Failed to delete todo",
                description:
                    error.response?.data?.message || "Please try again.",
            });
        }
    };

    return (
        <div className="min-h-screen bg-background">
            <header className="border-b border-border bg-card">
                <div className="max-w-3xl mx-auto px-4 py-4 flex items-center justify-between">
                    <div className="flex items-center gap-3">
                        <div className="bg-foreground text-background rounded-xl p-2">
                            <CheckCircle2 className="h-6 w-6" />
                        </div>
                        <h1 className="text-2xl font-bold">TaskFlow</h1>
                    </div>
                    <Button variant="ghost" size="sm" onClick={onLogout}>
                        <LogOut className="h-4 w-4 mr-2" />
                        Logout
                    </Button>
                </div>
            </header>

            <main className="max-w-3xl mx-auto px-4 py-8">
                <div className="space-y-6">
                    <Card>
                        <CardHeader className="pb-4">
                            <h2 className="text-lg font-semibold">
                                Add new task
                            </h2>
                        </CardHeader>
                        <CardContent>
                            <form
                                onSubmit={handleAddTodo}
                                className="flex gap-2"
                            >
                                <Input
                                    type="text"
                                    placeholder="What needs to be done?"
                                    value={newTodo}
                                    onChange={(e) => setNewTodo(e.target.value)}
                                    disabled={isLoading}
                                    className="flex-1"
                                />
                                <Button
                                    type="submit"
                                    disabled={isLoading || !newTodo.trim()}
                                >
                                    {isLoading ? (
                                        <Loader2 className="h-4 w-4 animate-spin" />
                                    ) : (
                                        <>
                                            <Plus className="h-4 w-4 mr-2" />
                                            Add
                                        </>
                                    )}
                                </Button>
                            </form>
                        </CardContent>
                    </Card>

                    <div className="space-y-4">
                        <h2 className="text-xl font-semibold">Your tasks</h2>
                        {isFetching ? (
                            <Card>
                                <CardContent className="py-8 flex justify-center">
                                    <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
                                </CardContent>
                            </Card>
                        ) : todos.length === 0 ? (
                            <Card>
                                <CardContent className="py-12 text-center text-muted-foreground">
                                    <CheckCircle2 className="h-12 w-12 mx-auto mb-4 opacity-50" />
                                    <p className="text-lg">No tasks yet</p>
                                    <p className="text-sm mt-2">
                                        Add your first task to get started
                                    </p>
                                </CardContent>
                            </Card>
                        ) : (
                            <div className="space-y-2">
                                {todos.map((todo) => (
                                    <Card
                                        key={todo.todoId}
                                        className="transition-all hover:shadow-md"
                                    >
                                        <CardContent className="py-4">
                                            <div className="flex items-center gap-3">
                                                <Checkbox
                                                    id={`todo-${todo.todoId}`}
                                                    checked={todo.completed}
                                                    onCheckedChange={() =>
                                                        handleToggleTodo(
                                                            todo.todoId,
                                                        )
                                                    }
                                                />
                                                <label
                                                    htmlFor={`todo-${todo.todoId}`}
                                                    className={`flex-1 cursor-pointer select-none ${
                                                        todo.completed
                                                            ? "line-through text-muted-foreground"
                                                            : "text-foreground"
                                                    }`}
                                                >
                                                    {todo.todoContent}
                                                </label>
                                                <Button
                                                    variant="ghost"
                                                    size="icon"
                                                    onClick={() =>
                                                        handleDeleteTodo(
                                                            todo.todoId,
                                                        )
                                                    }
                                                    className="text-destructive hover:text-destructive hover:bg-destructive/10"
                                                >
                                                    <Trash2 className="h-4 w-4" />
                                                </Button>
                                            </div>
                                        </CardContent>
                                    </Card>
                                ))}
                            </div>
                        )}
                    </div>
                </div>
            </main>
        </div>
    );
}
