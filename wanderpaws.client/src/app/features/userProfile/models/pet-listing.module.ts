import { UserDto } from "../../auth/models/user.model";
import { PetDto } from "./pet.module";

export interface PetListingDto{
    id: number,
    typeId: number,
    typeName: string,
    userDetails: UserDto,
    petDetails: PetDto,
    title: string,
    description: string,
    statusId: number,
    statusName: string,
    imageUrl: string,
    createdAt: Date,
    modifiedAt?: Date | null
}

export interface CreatePetListingCommand{
    typeId: number,
//     petId?: number;  // Existing pet
//   newPet?: Partial<PetDto>;  // Or create new
    petId: number,
    title: string,
    description: string,
    imageUrl?: string
}

export interface UpdatePetListingCommand{
    id: number,
    typeId: number,
    petId: number,
    title: string,
    description: string,
    imageUrl?: string
}