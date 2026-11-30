declare module "node:sqlite" {
    interface Statement {
        run(...params: any[]): Promise<void>;
        all(): Promise<any[]>;
        get(...params: any[]): Promise<any>;
        finalize(): Promise<void>;
        close(): Promise<void>;
    }
    interface Database {
        prepare(sql: string): Promise<Statement>;
        exec(sql: string): Promise<void>;
        close(): Promise<void>;
    }
    interface DatabaseSync {
        prepare(sql: string): any;
        exec(sql: string): void;
        close(): void;
    }
    class DatabaseSync implements DatabaseSync {
        constructor(filename: string);
        prepare(sql: string): any;
        exec(sql: string): void;
        close(): void;
    }
    function Database(filename: string): Database;
    class Database {
        constructor(filename: string);
        prepare(sql: string): Promise<Statement>;
        exec(sql: string): Promise<void>;
        close(): Promise<void>;
    }
}
export {};
//# sourceMappingURL=_sqlite.dd.d.ts.map