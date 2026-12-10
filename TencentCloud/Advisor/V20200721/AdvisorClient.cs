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

namespace TencentCloud.Advisor.V20200721
{

   using System.Threading.Tasks;
   using TencentCloud.Advisor.V20200721.Models;

   public class AdvisorClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "advisor.tencentcloudapi.com";
       private const string version = "2020-07-21";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public AdvisorClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public AdvisorClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 开启智能顾问授权。会同步开启报告解读和云架构协作权限
        /// </summary>
        /// <param name="req"><see cref="CreateAdvisorAuthorizationRequest"/></param>
        /// <returns><see cref="CreateAdvisorAuthorizationResponse"/></returns>
        public Task<CreateAdvisorAuthorizationResponse> CreateAdvisorAuthorization(CreateAdvisorAuthorizationRequest req)
        {
            return InternalRequestAsync<CreateAdvisorAuthorizationResponse>(req, "CreateAdvisorAuthorization");
        }

        /// <summary>
        /// 开启智能顾问授权。会同步开启报告解读和云架构协作权限
        /// </summary>
        /// <param name="req"><see cref="CreateAdvisorAuthorizationRequest"/></param>
        /// <returns><see cref="CreateAdvisorAuthorizationResponse"/></returns>
        public CreateAdvisorAuthorizationResponse CreateAdvisorAuthorizationSync(CreateAdvisorAuthorizationRequest req)
        {
            return InternalRequestAsync<CreateAdvisorAuthorizationResponse>(req, "CreateAdvisorAuthorization")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于查询评估项的信息
        /// </summary>
        /// <param name="req"><see cref="DescribeStrategiesRequest"/></param>
        /// <returns><see cref="DescribeStrategiesResponse"/></returns>
        public Task<DescribeStrategiesResponse> DescribeStrategies(DescribeStrategiesRequest req)
        {
            return InternalRequestAsync<DescribeStrategiesResponse>(req, "DescribeStrategies");
        }

        /// <summary>
        /// 用于查询评估项的信息
        /// </summary>
        /// <param name="req"><see cref="DescribeStrategiesRequest"/></param>
        /// <returns><see cref="DescribeStrategiesResponse"/></returns>
        public DescribeStrategiesResponse DescribeStrategiesSync(DescribeStrategiesRequest req)
        {
            return InternalRequestAsync<DescribeStrategiesResponse>(req, "DescribeStrategies")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询评估项风险实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskStrategyRisksRequest"/></param>
        /// <returns><see cref="DescribeTaskStrategyRisksResponse"/></returns>
        public Task<DescribeTaskStrategyRisksResponse> DescribeTaskStrategyRisks(DescribeTaskStrategyRisksRequest req)
        {
            return InternalRequestAsync<DescribeTaskStrategyRisksResponse>(req, "DescribeTaskStrategyRisks");
        }

        /// <summary>
        /// 查询评估项风险实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskStrategyRisksRequest"/></param>
        /// <returns><see cref="DescribeTaskStrategyRisksResponse"/></returns>
        public DescribeTaskStrategyRisksResponse DescribeTaskStrategyRisksSync(DescribeTaskStrategyRisksRequest req)
        {
            return InternalRequestAsync<DescribeTaskStrategyRisksResponse>(req, "DescribeTaskStrategyRisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
