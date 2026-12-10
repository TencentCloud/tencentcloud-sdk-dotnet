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

namespace TencentCloud.Car.V20220110
{

   using System.Threading.Tasks;
   using TencentCloud.Car.V20220110.Models;

   public class CarClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "car.tencentcloudapi.com";
       private const string version = "2022-01-10";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public CarClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public CarClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 本接口用于申请并发。接口超时时间：20秒。
        /// </summary>
        /// <param name="req"><see cref="ApplyConcurrentRequest"/></param>
        /// <returns><see cref="ApplyConcurrentResponse"/></returns>
        public Task<ApplyConcurrentResponse> ApplyConcurrent(ApplyConcurrentRequest req)
        {
            return InternalRequestAsync<ApplyConcurrentResponse>(req, "ApplyConcurrent");
        }

        /// <summary>
        /// 本接口用于申请并发。接口超时时间：20秒。
        /// </summary>
        /// <param name="req"><see cref="ApplyConcurrentRequest"/></param>
        /// <returns><see cref="ApplyConcurrentResponse"/></returns>
        public ApplyConcurrentResponse ApplyConcurrentSync(ApplyConcurrentRequest req)
        {
            return InternalRequestAsync<ApplyConcurrentResponse>(req, "ApplyConcurrent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 MCP Token（签发令牌）
        /// </summary>
        /// <param name="req"><see cref="CreateMCPTokenRequest"/></param>
        /// <returns><see cref="CreateMCPTokenResponse"/></returns>
        public Task<CreateMCPTokenResponse> CreateMCPToken(CreateMCPTokenRequest req)
        {
            return InternalRequestAsync<CreateMCPTokenResponse>(req, "CreateMCPToken");
        }

        /// <summary>
        /// 创建 MCP Token（签发令牌）
        /// </summary>
        /// <param name="req"><see cref="CreateMCPTokenRequest"/></param>
        /// <returns><see cref="CreateMCPTokenResponse"/></returns>
        public CreateMCPTokenResponse CreateMCPTokenSync(CreateMCPTokenRequest req)
        {
            return InternalRequestAsync<CreateMCPTokenResponse>(req, "CreateMCPToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建会话。接口超时时间：5秒。
        /// </summary>
        /// <param name="req"><see cref="CreateSessionRequest"/></param>
        /// <returns><see cref="CreateSessionResponse"/></returns>
        public Task<CreateSessionResponse> CreateSession(CreateSessionRequest req)
        {
            return InternalRequestAsync<CreateSessionResponse>(req, "CreateSession");
        }

        /// <summary>
        /// 本接口用于创建会话。接口超时时间：5秒。
        /// </summary>
        /// <param name="req"><see cref="CreateSessionRequest"/></param>
        /// <returns><see cref="CreateSessionResponse"/></returns>
        public CreateSessionResponse CreateSessionSync(CreateSessionRequest req)
        {
            return InternalRequestAsync<CreateSessionResponse>(req, "CreateSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取并发计数
        /// </summary>
        /// <param name="req"><see cref="DescribeConcurrentCountRequest"/></param>
        /// <returns><see cref="DescribeConcurrentCountResponse"/></returns>
        public Task<DescribeConcurrentCountResponse> DescribeConcurrentCount(DescribeConcurrentCountRequest req)
        {
            return InternalRequestAsync<DescribeConcurrentCountResponse>(req, "DescribeConcurrentCount");
        }

        /// <summary>
        /// 获取并发计数
        /// </summary>
        /// <param name="req"><see cref="DescribeConcurrentCountRequest"/></param>
        /// <returns><see cref="DescribeConcurrentCountResponse"/></returns>
        public DescribeConcurrentCountResponse DescribeConcurrentCountSync(DescribeConcurrentCountRequest req)
        {
            return InternalRequestAsync<DescribeConcurrentCountResponse>(req, "DescribeConcurrentCount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 MCP Token 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMCPTokensRequest"/></param>
        /// <returns><see cref="DescribeMCPTokensResponse"/></returns>
        public Task<DescribeMCPTokensResponse> DescribeMCPTokens(DescribeMCPTokensRequest req)
        {
            return InternalRequestAsync<DescribeMCPTokensResponse>(req, "DescribeMCPTokens");
        }

        /// <summary>
        /// 查询 MCP Token 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMCPTokensRequest"/></param>
        /// <returns><see cref="DescribeMCPTokensResponse"/></returns>
        public DescribeMCPTokensResponse DescribeMCPTokensSync(DescribeMCPTokensRequest req)
        {
            return InternalRequestAsync<DescribeMCPTokensResponse>(req, "DescribeMCPTokens")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 销毁会话。如果该会话开启了云端推流，那么销毁会话时会结束云端推流。
        /// </summary>
        /// <param name="req"><see cref="DestroySessionRequest"/></param>
        /// <returns><see cref="DestroySessionResponse"/></returns>
        public Task<DestroySessionResponse> DestroySession(DestroySessionRequest req)
        {
            return InternalRequestAsync<DestroySessionResponse>(req, "DestroySession");
        }

        /// <summary>
        /// 销毁会话。如果该会话开启了云端推流，那么销毁会话时会结束云端推流。
        /// </summary>
        /// <param name="req"><see cref="DestroySessionRequest"/></param>
        /// <returns><see cref="DestroySessionResponse"/></returns>
        public DestroySessionResponse DestroySessionSync(DestroySessionRequest req)
        {
            return InternalRequestAsync<DestroySessionResponse>(req, "DestroySession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 续期 MCP Token（续期令牌）
        /// </summary>
        /// <param name="req"><see cref="RenewMCPTokenRequest"/></param>
        /// <returns><see cref="RenewMCPTokenResponse"/></returns>
        public Task<RenewMCPTokenResponse> RenewMCPToken(RenewMCPTokenRequest req)
        {
            return InternalRequestAsync<RenewMCPTokenResponse>(req, "RenewMCPToken");
        }

        /// <summary>
        /// 续期 MCP Token（续期令牌）
        /// </summary>
        /// <param name="req"><see cref="RenewMCPTokenRequest"/></param>
        /// <returns><see cref="RenewMCPTokenResponse"/></returns>
        public RenewMCPTokenResponse RenewMCPTokenSync(RenewMCPTokenRequest req)
        {
            return InternalRequestAsync<RenewMCPTokenResponse>(req, "RenewMCPToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开始云端推流。云端推流 codec 根据客户端（SDK）能力来自动选择，默认优先顺序为 H265、H264、VP8、VP9。
        /// </summary>
        /// <param name="req"><see cref="StartPublishStreamRequest"/></param>
        /// <returns><see cref="StartPublishStreamResponse"/></returns>
        public Task<StartPublishStreamResponse> StartPublishStream(StartPublishStreamRequest req)
        {
            return InternalRequestAsync<StartPublishStreamResponse>(req, "StartPublishStream");
        }

        /// <summary>
        /// 开始云端推流。云端推流 codec 根据客户端（SDK）能力来自动选择，默认优先顺序为 H265、H264、VP8、VP9。
        /// </summary>
        /// <param name="req"><see cref="StartPublishStreamRequest"/></param>
        /// <returns><see cref="StartPublishStreamResponse"/></returns>
        public StartPublishStreamResponse StartPublishStreamSync(StartPublishStreamRequest req)
        {
            return InternalRequestAsync<StartPublishStreamResponse>(req, "StartPublishStream")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开始云端推流到指定URL。云端推流 codec 根据客户端（SDK）能力来自动选择，默认优先顺序为 H265、H264、VP8、VP9。该推流方式需要单独计费，详细计费方式请查看[指定地址推流费用说明](https://cloud.tencent.com/document/product/1547/72168#98ac188a-d122-4caf-88be-05268ecefdf6)
        /// </summary>
        /// <param name="req"><see cref="StartPublishStreamWithURLRequest"/></param>
        /// <returns><see cref="StartPublishStreamWithURLResponse"/></returns>
        public Task<StartPublishStreamWithURLResponse> StartPublishStreamWithURL(StartPublishStreamWithURLRequest req)
        {
            return InternalRequestAsync<StartPublishStreamWithURLResponse>(req, "StartPublishStreamWithURL");
        }

        /// <summary>
        /// 开始云端推流到指定URL。云端推流 codec 根据客户端（SDK）能力来自动选择，默认优先顺序为 H265、H264、VP8、VP9。该推流方式需要单独计费，详细计费方式请查看[指定地址推流费用说明](https://cloud.tencent.com/document/product/1547/72168#98ac188a-d122-4caf-88be-05268ecefdf6)
        /// </summary>
        /// <param name="req"><see cref="StartPublishStreamWithURLRequest"/></param>
        /// <returns><see cref="StartPublishStreamWithURLResponse"/></returns>
        public StartPublishStreamWithURLResponse StartPublishStreamWithURLSync(StartPublishStreamWithURLRequest req)
        {
            return InternalRequestAsync<StartPublishStreamWithURLResponse>(req, "StartPublishStreamWithURL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止云端推流
        /// </summary>
        /// <param name="req"><see cref="StopPublishStreamRequest"/></param>
        /// <returns><see cref="StopPublishStreamResponse"/></returns>
        public Task<StopPublishStreamResponse> StopPublishStream(StopPublishStreamRequest req)
        {
            return InternalRequestAsync<StopPublishStreamResponse>(req, "StopPublishStream");
        }

        /// <summary>
        /// 停止云端推流
        /// </summary>
        /// <param name="req"><see cref="StopPublishStreamRequest"/></param>
        /// <returns><see cref="StopPublishStreamResponse"/></returns>
        public StopPublishStreamResponse StopPublishStreamSync(StopPublishStreamRequest req)
        {
            return InternalRequestAsync<StopPublishStreamResponse>(req, "StopPublishStream")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
