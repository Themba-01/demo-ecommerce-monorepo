import type { Language } from '~core/enums/language.enum';

export type User = {
  id?: string;
  createdAt?: string;
  updatedAt?: string;
  email: string;
  name?: string | null; // Allow null for form controls
  language?: Language | null; // Allow null for form controls
  favouritePokemonId?: number | string; // Allow string for API flexibility
  caughtPokemonIds?: number[] | null; // Allow null for safety
};