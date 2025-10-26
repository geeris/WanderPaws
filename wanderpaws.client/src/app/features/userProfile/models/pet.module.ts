export interface PetDto{
    id: number,
    name: string,
    ownerId?: number | null,
    ownerName: string,
    petType: string,
    breed: string,
    gender: string,
    age: string,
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