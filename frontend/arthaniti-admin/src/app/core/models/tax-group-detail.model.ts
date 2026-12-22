export interface TaxGroupDetailResponseDto {
  taxGroupDetailId: number;
  taxGroupId: number;
  taxGroupName: string | null;
  taxRateId: number;
  taxName: string | null;
  taxComponent: string | null;
  taxType: string | null;
  rate: number;
  sequence: number;
  isActive: boolean;
  createdAt: string;
}

export interface TaxGroupDetailCreateDto {
  taxGroupId: number;
  taxRateId: number;
  sequence: number;
  isActive: boolean;
}

export type TaxGroupDetailUpdateDto = TaxGroupDetailCreateDto;