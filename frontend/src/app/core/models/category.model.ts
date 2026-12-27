export interface Category {
  id: number;
  name: string;
  description: string | null;
}

export interface CreateCategoryDto {
  name: string;
  description: string | null;
}

export interface UpdateCategoryDto {
  name: string;
  description: string | null;
}
