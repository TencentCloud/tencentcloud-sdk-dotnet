/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Svp.V20240125
{

   using System.Threading.Tasks;
   using TencentCloud.Svp.V20240125.Models;

   public class SvpClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "svp.tencentcloudapi.com";
       private const string version = "2024-01-25";
       private const string sdkVersion = "SDK_NET_3.0.1562";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public SvpClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public SvpClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 创建节省计划订单
        /// </summary>
        /// <param name="req"><see cref="CreateSavingPlanOrderRequest"/></param>
        /// <returns><see cref="CreateSavingPlanOrderResponse"/></returns>
        public Task<CreateSavingPlanOrderResponse> CreateSavingPlanOrder(CreateSavingPlanOrderRequest req)
        {
            return InternalRequestAsync<CreateSavingPlanOrderResponse>(req, "CreateSavingPlanOrder");
        }

        /// <summary>
        /// 创建节省计划订单
        /// </summary>
        /// <param name="req"><see cref="CreateSavingPlanOrderRequest"/></param>
        /// <returns><see cref="CreateSavingPlanOrderResponse"/></returns>
        public CreateSavingPlanOrderResponse CreateSavingPlanOrderSync(CreateSavingPlanOrderRequest req)
        {
            return InternalRequestAsync<CreateSavingPlanOrderResponse>(req, "CreateSavingPlanOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前用户节省计划覆盖率明细数据，如无特别说明，金额单位均为元（国内站）或者美元（国际站）。
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanCoverageRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanCoverageResponse"/></returns>
        public Task<DescribeSavingPlanCoverageResponse> DescribeSavingPlanCoverage(DescribeSavingPlanCoverageRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanCoverageResponse>(req, "DescribeSavingPlanCoverage");
        }

        /// <summary>
        /// 查询当前用户节省计划覆盖率明细数据，如无特别说明，金额单位均为元（国内站）或者美元（国际站）。
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanCoverageRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanCoverageResponse"/></returns>
        public DescribeSavingPlanCoverageResponse DescribeSavingPlanCoverageSync(DescribeSavingPlanCoverageRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanCoverageResponse>(req, "DescribeSavingPlanCoverage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询节省计划抵扣明细
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanDeductRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanDeductResponse"/></returns>
        public Task<DescribeSavingPlanDeductResponse> DescribeSavingPlanDeduct(DescribeSavingPlanDeductRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanDeductResponse>(req, "DescribeSavingPlanDeduct");
        }

        /// <summary>
        /// 查询节省计划抵扣明细
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanDeductRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanDeductResponse"/></returns>
        public DescribeSavingPlanDeductResponse DescribeSavingPlanDeductSync(DescribeSavingPlanDeductRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanDeductResponse>(req, "DescribeSavingPlanDeduct")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前用户在指定时段内的节省计划总览明细数据
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanOverviewRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanOverviewResponse"/></returns>
        public Task<DescribeSavingPlanOverviewResponse> DescribeSavingPlanOverview(DescribeSavingPlanOverviewRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanOverviewResponse>(req, "DescribeSavingPlanOverview");
        }

        /// <summary>
        /// 查询当前用户在指定时段内的节省计划总览明细数据
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanOverviewRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanOverviewResponse"/></returns>
        public DescribeSavingPlanOverviewResponse DescribeSavingPlanOverviewSync(DescribeSavingPlanOverviewRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanOverviewResponse>(req, "DescribeSavingPlanOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前用户在指定时段内的节省计划使用率明细数据
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanUsageRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanUsageResponse"/></returns>
        public Task<DescribeSavingPlanUsageResponse> DescribeSavingPlanUsage(DescribeSavingPlanUsageRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanUsageResponse>(req, "DescribeSavingPlanUsage");
        }

        /// <summary>
        /// 查询当前用户在指定时段内的节省计划使用率明细数据
        /// </summary>
        /// <param name="req"><see cref="DescribeSavingPlanUsageRequest"/></param>
        /// <returns><see cref="DescribeSavingPlanUsageResponse"/></returns>
        public DescribeSavingPlanUsageResponse DescribeSavingPlanUsageSync(DescribeSavingPlanUsageRequest req)
        {
            return InternalRequestAsync<DescribeSavingPlanUsageResponse>(req, "DescribeSavingPlanUsage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
