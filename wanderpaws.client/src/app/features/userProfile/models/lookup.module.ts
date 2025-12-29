export interface BaseLookup {
  id: number;
  name: string;
}

export type PetType = BaseLookup;
export type Breed = BaseLookup;
export type PetSize = BaseLookup;
export type PetGender = BaseLookup;
export type PetAge = BaseLookup;

export interface PetLookupDto {
  petTypes: PetType[];
  breeds: Breed[];
  sizes: PetSize[];
  genders: PetGender[];
  ages: PetAge[];
}

export interface BreedDto extends BaseLookup {

}