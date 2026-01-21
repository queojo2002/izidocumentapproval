import { FetchBaseQueryError } from "@reduxjs/toolkit/query";
import { UploadFile } from "antd";
import dayjs from "dayjs";
import customParseFormat from "dayjs/plugin/customParseFormat";
import localizedFormat from "dayjs/plugin/localizedFormat";
import timezone from "dayjs/plugin/timezone";
import utc from "dayjs/plugin/utc";
import { uploadAttachment, uploadPrintApp } from "~/API/services/TaskManagement.service";
import { HandleError } from "~/package/admin/components";

dayjs.extend(utc);
dayjs.extend(localizedFormat);
dayjs.extend(customParseFormat);
dayjs.extend(timezone);

interface ErrorFormObject {
  [key: string | number]: string | ErrorFormObject | ErrorFormObject[];
}

interface EntityError {
  status: 422;
  data: {
    error: ErrorFormObject;
  };
}

export function isFetchBaseQueryError(error: unknown): error is FetchBaseQueryError {
  return typeof error === "object" && error !== null && "status" in error;
}

export function isErrorWithMessage(error: unknown): error is { message: string } {
  return (
    typeof error === "object" && error !== null && "message" in error && typeof (error as any).message === "string"
  );
}

export function isEntityError(error: unknown): error is EntityError {
  return (
    isFetchBaseQueryError(error) &&
    error.status === 422 &&
    typeof error.data === "object" &&
    error.data !== null &&
    !(error.data instanceof Array)
  );
}

export function convertByteArrayToUint8Array(content: string) {
  const byteCharacters = atob(content);
  const byteNumbers = new Array(byteCharacters.length);
  for (let i = 0; i < byteCharacters.length; i++) {
    byteNumbers[i] = byteCharacters.charCodeAt(i);
  }
  const byteArray = new Uint8Array(byteNumbers);
  return byteArray;
}

export function uuidv4() {
  return "xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx".replace(/[xy]/g, function (c) {
    const r = (Math.random() * 16) | 0,
      v = c == "x" ? r : (r & 0x3) | 0x8;

    return v.toString(16);
  });
}

export const mapAttachmentToUploadFile = (attachments: any[]): UploadFile[] => {
  return attachments.map((attachment) => ({
    id: attachment.id,
    uid: attachment.attachmentFileId,
    name: attachment.fileName,
    size: attachment.size,
    type: attachment.type,
    status: "done",
    url: attachment.fileUniqueName,
    linkDownload: attachment.linkDownload,
    extension: attachment.extension
  }));
};

export function convertToTimeZone(date: any, timeZone: string) {
  const resultDayJs = dayjs.utc(date);
  const resultDayJsInTimeZone = resultDayJs.tz(timeZone).format();
  return resultDayJsInTimeZone;
}

export const uploadFiles = async (files: any[]) => {
  const formData = new FormData();
  files.forEach((file) => {
    formData.append("files", file.originFileObj);
  });

  try {
    const response = await uploadAttachment(formData);
    return response;
  } catch (error: any) {
    await HandleError(error);
  }
};
export const uploadPrintFiles = async (files: any[]) => {
  const formData = new FormData();
  files.forEach((file) => {
    formData.append("files", file.originFileObj);
  });

  try {
    const response = await uploadPrintApp(formData);
    return response;
  } catch (error: any) {
    await HandleError(error);
  }
};
export function formatCurrencyVND(amount: number) {
  if (amount === null || amount === undefined) return "";

  return (
    new Intl.NumberFormat("vi-VN", {
      currency: "VND",
      minimumFractionDigits: 0,
      maximumFractionDigits: 0
    }).format(amount) + " VND"
  );
}
