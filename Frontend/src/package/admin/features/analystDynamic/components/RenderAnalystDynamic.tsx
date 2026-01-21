import { Spin } from "antd";
import dayjs from "dayjs";
import "gantt-task-react/dist/index.css";
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { useGetAppIdByMenusUrlQuery } from "~/API/services/Menu.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { DashboardAnalystDynamic } from "./DashboardAnalystDynamic";
import { ReportAnalystDynamic } from "./ReportAnalystDynamic";

function _RenderAnalystDynamic() {
  const { analystCode } = useParams();
  const [appId, setAppId] = useState<string | null>(null);

  const { data: AppIdByMenusUrl, isLoading: LoadingAppIdByMenusUrl } = useGetAppIdByMenusUrlQuery(
    {
      menusUrl: analystCode!
    },
    {
      skip: !analystCode
    }
  );

  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const createdByUser = ListUser?.listPayload?.find(
    (x: any) => x.id === AppIdByMenusUrl?.payload?.app?.createdBy
  )?.fullName;

  const updatedAt = AppIdByMenusUrl?.payload?.app?.updatedAt
    ? dayjs(AppIdByMenusUrl.payload.app.updatedAt).format("DD/MM/YYYY hh:mm:ss")
    : "";

  useEffect(() => {
    if (AppIdByMenusUrl?.payload) {
      setAppId(AppIdByMenusUrl?.payload?.app?.id);
    }
  }, [AppIdByMenusUrl]);

  return (
    <Spin spinning={LoadingAppIdByMenusUrl || LoadingListUser}>
      {AppIdByMenusUrl?.payload?.analyst?.type === 1 ? (
        <ReportAnalystDynamic
          appDataByIdMenusUrl={AppIdByMenusUrl?.payload ?? null}
          appName={AppIdByMenusUrl?.payload?.app?.appName ?? ""}
          appCode={AppIdByMenusUrl?.payload?.app?.appCode ?? ""}
          createdByUser={createdByUser ?? ""}
          updatedAt={updatedAt ?? ""}
          ListUser={ListUser?.listPayload ?? []}
          appId={appId ?? ""}
        />
      ) : AppIdByMenusUrl?.payload?.analyst?.type === 2 ? (
        <DashboardAnalystDynamic
          appDataByIdMenusUrl={AppIdByMenusUrl?.payload}
          appName={AppIdByMenusUrl?.payload?.app?.appName ?? ""}
          appCode={AppIdByMenusUrl?.payload?.app?.appCode ?? ""}
          createdByUser={createdByUser ?? ""}
          updatedAt={updatedAt ?? ""}
        />
      ) : null}
    </Spin>
  );
}

export const RenderAnalystDynamic = WithErrorBoundaryCustom(_RenderAnalystDynamic);
