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

namespace TencentCloud.Cdz.V20221123
{

   using System.Threading.Tasks;
   using TencentCloud.Cdz.V20221123.Models;

   public class CdzClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "cdz.tencentcloudapi.com";
       private const string version = "2022-11-23";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public CdzClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public CdzClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 查询可用区的Host和Host上部署的实例
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudDedicatedZoneHostsRequest"/></param>
        /// <returns><see cref="DescribeCloudDedicatedZoneHostsResponse"/></returns>
        public Task<DescribeCloudDedicatedZoneHostsResponse> DescribeCloudDedicatedZoneHosts(DescribeCloudDedicatedZoneHostsRequest req)
        {
            return InternalRequestAsync<DescribeCloudDedicatedZoneHostsResponse>(req, "DescribeCloudDedicatedZoneHosts");
        }

        /// <summary>
        /// 查询可用区的Host和Host上部署的实例
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudDedicatedZoneHostsRequest"/></param>
        /// <returns><see cref="DescribeCloudDedicatedZoneHostsResponse"/></returns>
        public DescribeCloudDedicatedZoneHostsResponse DescribeCloudDedicatedZoneHostsSync(DescribeCloudDedicatedZoneHostsRequest req)
        {
            return InternalRequestAsync<DescribeCloudDedicatedZoneHostsResponse>(req, "DescribeCloudDedicatedZoneHosts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询专属可用区各个垂直产品的资源使用情况
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudDedicatedZoneResourceSummaryRequest"/></param>
        /// <returns><see cref="DescribeCloudDedicatedZoneResourceSummaryResponse"/></returns>
        public Task<DescribeCloudDedicatedZoneResourceSummaryResponse> DescribeCloudDedicatedZoneResourceSummary(DescribeCloudDedicatedZoneResourceSummaryRequest req)
        {
            return InternalRequestAsync<DescribeCloudDedicatedZoneResourceSummaryResponse>(req, "DescribeCloudDedicatedZoneResourceSummary");
        }

        /// <summary>
        /// 查询专属可用区各个垂直产品的资源使用情况
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudDedicatedZoneResourceSummaryRequest"/></param>
        /// <returns><see cref="DescribeCloudDedicatedZoneResourceSummaryResponse"/></returns>
        public DescribeCloudDedicatedZoneResourceSummaryResponse DescribeCloudDedicatedZoneResourceSummarySync(DescribeCloudDedicatedZoneResourceSummaryRequest req)
        {
            return InternalRequestAsync<DescribeCloudDedicatedZoneResourceSummaryResponse>(req, "DescribeCloudDedicatedZoneResourceSummary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户可使用的专属可用区列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserAvailableCloudDedicatedZonesRequest"/></param>
        /// <returns><see cref="DescribeUserAvailableCloudDedicatedZonesResponse"/></returns>
        public Task<DescribeUserAvailableCloudDedicatedZonesResponse> DescribeUserAvailableCloudDedicatedZones(DescribeUserAvailableCloudDedicatedZonesRequest req)
        {
            return InternalRequestAsync<DescribeUserAvailableCloudDedicatedZonesResponse>(req, "DescribeUserAvailableCloudDedicatedZones");
        }

        /// <summary>
        /// 查询用户可使用的专属可用区列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserAvailableCloudDedicatedZonesRequest"/></param>
        /// <returns><see cref="DescribeUserAvailableCloudDedicatedZonesResponse"/></returns>
        public DescribeUserAvailableCloudDedicatedZonesResponse DescribeUserAvailableCloudDedicatedZonesSync(DescribeUserAvailableCloudDedicatedZonesRequest req)
        {
            return InternalRequestAsync<DescribeUserAvailableCloudDedicatedZonesResponse>(req, "DescribeUserAvailableCloudDedicatedZones")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
