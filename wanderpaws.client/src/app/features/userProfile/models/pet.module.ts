export interface PetDto{
    id: number,
    name: string,
    ownerId?: number | null,
    ownerName: string,
    petTypeId: number,
    petType: string,
    breedId: number,
    breed: string,
    genderId: number,
    gender: string,
    ageId: number,
    age: string,
    sizeId: number,
    size: string,
    imageUrl: string,
    qrCodeBase64: string
}

export interface CreatePetCommand{
    name: string,
    petTypeId: number,
    breedId: number,
    genderId: number,
    ageId: number,
    sizeId: number,
    imageUrl?: string
}

export interface UpdatePetCommand{
    id: number,
    name?: string,
    ownerId?: number,
    petTypeId?: number,
    breedId?: number,
    genderId?: number,
    ageId?: number,
    sizeId?: number,
    imageUrl?: number
}