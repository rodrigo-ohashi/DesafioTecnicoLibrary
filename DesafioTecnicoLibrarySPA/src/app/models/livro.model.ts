export interface Livro {
  id: number;
  titulo: string;
  autorId: number;
  autorNome: string;
  generoId: number;
  generoNome: string;
}

export interface CreateLivro {
  titulo: string;
  autorId: number;
  generoId: number;
}

export interface UpdateLivro {
  titulo: string;
  autorId: number;
  generoId: number;
}
