export interface MappingMenuDTO {
  id: string;
  idMenu: string;
  sort: number;
  created: Date;
  menuName: string;
  idParent: string;
  icon: string;
  appId: string;
  analystId: string;
  url: string;
  typeMenu: number;
  children: MappingMenuDTO[];
}
