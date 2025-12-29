export interface CreateUser {
  email: string;
  fullName: string;
  phoneNumber: string;
  password: string;
  confirmPassword: string;
}

export interface GetCurrentUserQuery{

}

export interface UserDto{
    id: number;
    fullName: string;
    email: string;
    phoneNumber: string;
    address: string;
    municipality: string;
    zipCode: number;
}

export interface UpdateUserCommand{
  id: number;
    fullName: string;
    email: string;
    phoneNumber: string;
    address: string;
    municipality: string;
    zipCode: number;
}