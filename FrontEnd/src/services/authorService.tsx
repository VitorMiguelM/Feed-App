import { api } from "./api";

export interface Author {
    id: number;
    name: string;
    role: string;
    avatar: string;
}

export function getAuthors() {
    return api<Author[]>("/Authors");
}

export function createAuthor(author: Omit<Author, "id">) {
    return api<Author, Omit<Author, "id">>("/Authors", {
        method: "POST",
        body: author
    });
}