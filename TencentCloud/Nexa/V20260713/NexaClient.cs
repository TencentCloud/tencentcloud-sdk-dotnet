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

namespace TencentCloud.Nexa.V20260713
{

   using System.Threading.Tasks;
   using TencentCloud.Nexa.V20260713.Models;

   public class NexaClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "nexa.tencentcloudapi.com";
       private const string version = "2026-07-13";
       private const string sdkVersion = "SDK_NET_3.0.1555";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public NexaClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public NexaClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// <p>在指定实例上创建数据库账号。账号在实例当前运行的数据面节点上执行创建，创建成功后自动授予全局全部权限（GRANT ALL PRIVILEGES ON *.*.*）；实例未运行到可连接状态或节点不可达时创建失败；同名同可登录主机（Host）的账号已存在时返回 InvalidParameterValue.AccountExists</p>
        /// </summary>
        /// <param name="req"><see cref="CreateInstanceAccountRequest"/></param>
        /// <returns><see cref="CreateInstanceAccountResponse"/></returns>
        public Task<CreateInstanceAccountResponse> CreateInstanceAccount(CreateInstanceAccountRequest req)
        {
            return InternalRequestAsync<CreateInstanceAccountResponse>(req, "CreateInstanceAccount");
        }

        /// <summary>
        /// <p>在指定实例上创建数据库账号。账号在实例当前运行的数据面节点上执行创建，创建成功后自动授予全局全部权限（GRANT ALL PRIVILEGES ON *.*.*）；实例未运行到可连接状态或节点不可达时创建失败；同名同可登录主机（Host）的账号已存在时返回 InvalidParameterValue.AccountExists</p>
        /// </summary>
        /// <param name="req"><see cref="CreateInstanceAccountRequest"/></param>
        /// <returns><see cref="CreateInstanceAccountResponse"/></returns>
        public CreateInstanceAccountResponse CreateInstanceAccountSync(CreateInstanceAccountRequest req)
        {
            return InternalRequestAsync<CreateInstanceAccountResponse>(req, "CreateInstanceAccount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>在指定地域与可用区下新开一套 Nexa 实例，异步执行：调用成功后立即返回实例ID列表与流程ID，实例状态置为 creating，资源创建、组件部署与初始化由后台流程完成，可调用 DescribeInstances 或 DescribeInstanceDetail 按 InstanceId 轮询直至 running。支持在创建时一并开通搜索引擎、分析引擎、宽表引擎、NTS 传输服务与 AI 计算引擎，并可启用 GooseFS 缓存加速。地域与可用区需为已开放售卖的组合（见 DescribeSaleInfo），Cpu 与 Memory 需命中 DescribeSpecs 返回的售卖档位。当前版本一次请求只创建一个实例。</p>
        /// </summary>
        /// <param name="req"><see cref="CreateInstancesRequest"/></param>
        /// <returns><see cref="CreateInstancesResponse"/></returns>
        public Task<CreateInstancesResponse> CreateInstances(CreateInstancesRequest req)
        {
            return InternalRequestAsync<CreateInstancesResponse>(req, "CreateInstances");
        }

        /// <summary>
        /// <p>在指定地域与可用区下新开一套 Nexa 实例，异步执行：调用成功后立即返回实例ID列表与流程ID，实例状态置为 creating，资源创建、组件部署与初始化由后台流程完成，可调用 DescribeInstances 或 DescribeInstanceDetail 按 InstanceId 轮询直至 running。支持在创建时一并开通搜索引擎、分析引擎、宽表引擎、NTS 传输服务与 AI 计算引擎，并可启用 GooseFS 缓存加速。地域与可用区需为已开放售卖的组合（见 DescribeSaleInfo），Cpu 与 Memory 需命中 DescribeSpecs 返回的售卖档位。当前版本一次请求只创建一个实例。</p>
        /// </summary>
        /// <param name="req"><see cref="CreateInstancesRequest"/></param>
        /// <returns><see cref="CreateInstancesResponse"/></returns>
        public CreateInstancesResponse CreateInstancesSync(CreateInstancesRequest req)
        {
            return InternalRequestAsync<CreateInstancesResponse>(req, "CreateInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询指定实例下的数据库账号列表。不返回引擎内置账号（root、nexa）；支持按账号名精确筛选与分页，账号信息实时来自引擎</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceAccountsRequest"/></param>
        /// <returns><see cref="DescribeInstanceAccountsResponse"/></returns>
        public Task<DescribeInstanceAccountsResponse> DescribeInstanceAccounts(DescribeInstanceAccountsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceAccountsResponse>(req, "DescribeInstanceAccounts");
        }

        /// <summary>
        /// <p>查询指定实例下的数据库账号列表。不返回引擎内置账号（root、nexa）；支持按账号名精确筛选与分页，账号信息实时来自引擎</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceAccountsRequest"/></param>
        /// <returns><see cref="DescribeInstanceAccountsResponse"/></returns>
        public DescribeInstanceAccountsResponse DescribeInstanceAccountsSync(DescribeInstanceAccountsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceAccountsResponse>(req, "DescribeInstanceAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询实例各引擎的接入地址和开通状态，结果按 Nexa、Search、Analysis 和 WideTable 四个引擎分别返回。</p>
        /// <ul>
        ///   <li>Nexa 引擎固定返回 4 种连接方式。默认连接方式随实例创建开通，其余连接方式需调用 EnableInstanceConnection 接口开启。</li>
        ///   <li>Search、Analysis 和 WideTable 引擎未启用或尚未建成时，对应的连接列表为空数组。</li>
        /// </ul>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceConnectionRequest"/></param>
        /// <returns><see cref="DescribeInstanceConnectionResponse"/></returns>
        public Task<DescribeInstanceConnectionResponse> DescribeInstanceConnection(DescribeInstanceConnectionRequest req)
        {
            return InternalRequestAsync<DescribeInstanceConnectionResponse>(req, "DescribeInstanceConnection");
        }

        /// <summary>
        /// <p>查询实例各引擎的接入地址和开通状态，结果按 Nexa、Search、Analysis 和 WideTable 四个引擎分别返回。</p>
        /// <ul>
        ///   <li>Nexa 引擎固定返回 4 种连接方式。默认连接方式随实例创建开通，其余连接方式需调用 EnableInstanceConnection 接口开启。</li>
        ///   <li>Search、Analysis 和 WideTable 引擎未启用或尚未建成时，对应的连接列表为空数组。</li>
        /// </ul>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceConnectionRequest"/></param>
        /// <returns><see cref="DescribeInstanceConnectionResponse"/></returns>
        public DescribeInstanceConnectionResponse DescribeInstanceConnectionSync(DescribeInstanceConnectionRequest req)
        {
            return InternalRequestAsync<DescribeInstanceConnectionResponse>(req, "DescribeInstanceConnection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询单个实例的详细信息，包括基础信息、规格、网络、各引擎配置、TDE 与 GooseFS 开关、当前状态可执行的操作，以及创建/更新/到期/隔离时间</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeInstanceDetailResponse"/></returns>
        public Task<DescribeInstanceDetailResponse> DescribeInstanceDetail(DescribeInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDetailResponse>(req, "DescribeInstanceDetail");
        }

        /// <summary>
        /// <p>查询单个实例的详细信息，包括基础信息、规格、网络、各引擎配置、TDE 与 GooseFS 开关、当前状态可执行的操作，以及创建/更新/到期/隔离时间</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeInstanceDetailResponse"/></returns>
        public DescribeInstanceDetailResponse DescribeInstanceDetailSync(DescribeInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDetailResponse>(req, "DescribeInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询指定实例已启用的引擎配置，包括规格、节点数、内核版本、访问地址和创建时间。未启用的引擎不返回；宽表引擎未建成（creating 等中间态）时不返回</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceEnginesRequest"/></param>
        /// <returns><see cref="DescribeInstanceEnginesResponse"/></returns>
        public Task<DescribeInstanceEnginesResponse> DescribeInstanceEngines(DescribeInstanceEnginesRequest req)
        {
            return InternalRequestAsync<DescribeInstanceEnginesResponse>(req, "DescribeInstanceEngines");
        }

        /// <summary>
        /// <p>查询指定实例已启用的引擎配置，包括规格、节点数、内核版本、访问地址和创建时间。未启用的引擎不返回；宽表引擎未建成（creating 等中间态）时不返回</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceEnginesRequest"/></param>
        /// <returns><see cref="DescribeInstanceEnginesResponse"/></returns>
        public DescribeInstanceEnginesResponse DescribeInstanceEnginesSync(DescribeInstanceEnginesRequest req)
        {
            return InternalRequestAsync<DescribeInstanceEnginesResponse>(req, "DescribeInstanceEngines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询实例的 NTS 数据同步传输服务状态与规格。NTS 由 ntsmaster（固定 2 节点）与 nts 两个组件组成，两者共用一份 CPU/内存规格；未开启时 Status 为 disabled，规格与节点数均为 0</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceNTSRequest"/></param>
        /// <returns><see cref="DescribeInstanceNTSResponse"/></returns>
        public Task<DescribeInstanceNTSResponse> DescribeInstanceNTS(DescribeInstanceNTSRequest req)
        {
            return InternalRequestAsync<DescribeInstanceNTSResponse>(req, "DescribeInstanceNTS");
        }

        /// <summary>
        /// <p>查询实例的 NTS 数据同步传输服务状态与规格。NTS 由 ntsmaster（固定 2 节点）与 nts 两个组件组成，两者共用一份 CPU/内存规格；未开启时 Status 为 disabled，规格与节点数均为 0</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceNTSRequest"/></param>
        /// <returns><see cref="DescribeInstanceNTSResponse"/></returns>
        public DescribeInstanceNTSResponse DescribeInstanceNTSSync(DescribeInstanceNTSRequest req)
        {
            return InternalRequestAsync<DescribeInstanceNTSResponse>(req, "DescribeInstanceNTS")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询当前账号（按 AppId 隔离）下的实例列表，支持按实例ID、实例名称、状态筛选，并支持分页与排序；不传 Status 时默认排除已销毁（destroyed）的实例。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public Task<DescribeInstancesResponse> DescribeInstances(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances");
        }

        /// <summary>
        /// <p>查询当前账号（按 AppId 隔离）下的实例列表，支持按实例ID、实例名称、状态筛选，并支持分页与排序；不传 Status 时默认排除已销毁（destroyed）的实例。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public DescribeInstancesResponse DescribeInstancesSync(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询当前支持售卖的地域和可用区信息，包括每个可用区支持的磁盘类型</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeSaleInfoRequest"/></param>
        /// <returns><see cref="DescribeSaleInfoResponse"/></returns>
        public Task<DescribeSaleInfoResponse> DescribeSaleInfo(DescribeSaleInfoRequest req)
        {
            return InternalRequestAsync<DescribeSaleInfoResponse>(req, "DescribeSaleInfo");
        }

        /// <summary>
        /// <p>查询当前支持售卖的地域和可用区信息，包括每个可用区支持的磁盘类型</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeSaleInfoRequest"/></param>
        /// <returns><see cref="DescribeSaleInfoResponse"/></returns>
        public DescribeSaleInfoResponse DescribeSaleInfoSync(DescribeSaleInfoRequest req)
        {
            return InternalRequestAsync<DescribeSaleInfoResponse>(req, "DescribeSaleInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询指定引擎在购买页可选的售卖规格，包括 CPU、内存、磁盘范围和节点数范围。宽表引擎（Engine=WideTable）的档位由上游 TDSQL-B 提供，查询依赖上游服务可用；其余引擎的档位由 Nexa 维护</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeSpecsRequest"/></param>
        /// <returns><see cref="DescribeSpecsResponse"/></returns>
        public Task<DescribeSpecsResponse> DescribeSpecs(DescribeSpecsRequest req)
        {
            return InternalRequestAsync<DescribeSpecsResponse>(req, "DescribeSpecs");
        }

        /// <summary>
        /// <p>查询指定引擎在购买页可选的售卖规格，包括 CPU、内存、磁盘范围和节点数范围。宽表引擎（Engine=WideTable）的档位由上游 TDSQL-B 提供，查询依赖上游服务可用；其余引擎的档位由 Nexa 维护</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeSpecsRequest"/></param>
        /// <returns><see cref="DescribeSpecsResponse"/></returns>
        public DescribeSpecsResponse DescribeSpecsSync(DescribeSpecsRequest req)
        {
            return InternalRequestAsync<DescribeSpecsResponse>(req, "DescribeSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询当前可供购买和使用的内核版本列表。仅返回已开放使用且属于本产品的版本，新录入的版本排在前面</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeVersionsRequest"/></param>
        /// <returns><see cref="DescribeVersionsResponse"/></returns>
        public Task<DescribeVersionsResponse> DescribeVersions(DescribeVersionsRequest req)
        {
            return InternalRequestAsync<DescribeVersionsResponse>(req, "DescribeVersions");
        }

        /// <summary>
        /// <p>查询当前可供购买和使用的内核版本列表。仅返回已开放使用且属于本产品的版本，新录入的版本排在前面</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeVersionsRequest"/></param>
        /// <returns><see cref="DescribeVersionsResponse"/></returns>
        public DescribeVersionsResponse DescribeVersionsSync(DescribeVersionsRequest req)
        {
            return InternalRequestAsync<DescribeVersionsResponse>(req, "DescribeVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询实例所带宽表引擎的详情，包括集群实例ID、连接地址、状态、规格与逐节点磁盘明细。宽表引擎由 Nexa 代持创建外部 TDSQL-B 集群，未启用或未建成时返回 Enabled=false 且其余字段为空值；上游 TDSQL-B 不可达时不报错，返回 UpstreamUnreachable=true，上游来源的字段为零值，本地字段仍可用</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeWideTableEngineRequest"/></param>
        /// <returns><see cref="DescribeWideTableEngineResponse"/></returns>
        public Task<DescribeWideTableEngineResponse> DescribeWideTableEngine(DescribeWideTableEngineRequest req)
        {
            return InternalRequestAsync<DescribeWideTableEngineResponse>(req, "DescribeWideTableEngine");
        }

        /// <summary>
        /// <p>查询实例所带宽表引擎的详情，包括集群实例ID、连接地址、状态、规格与逐节点磁盘明细。宽表引擎由 Nexa 代持创建外部 TDSQL-B 集群，未启用或未建成时返回 Enabled=false 且其余字段为空值；上游 TDSQL-B 不可达时不报错，返回 UpstreamUnreachable=true，上游来源的字段为零值，本地字段仍可用</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeWideTableEngineRequest"/></param>
        /// <returns><see cref="DescribeWideTableEngineResponse"/></returns>
        public DescribeWideTableEngineResponse DescribeWideTableEngineSync(DescribeWideTableEngineRequest req)
        {
            return InternalRequestAsync<DescribeWideTableEngineResponse>(req, "DescribeWideTableEngine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>销毁实例（批量）。对每个实例启动一个独立的异步销毁流程，流程内部调用云巢执行真实删除；调用成功即返回，实例状态随后收敛为 destroying → destroyed。销毁不可逆，数据按产品规则保留。当前实现注意：不存在的实例会被静默跳过且不报错，若没有任何实例启动销毁流程则返回空 FlowId；不校验实例当前状态，creating 中的实例也可发起销毁；批量时对实例ID排序去重后逐个启动，FlowId 为第一个实际启动成功的销毁流程ID，各实例进度请按 InstanceId 查询</p>
        /// </summary>
        /// <param name="req"><see cref="DestroyInstancesRequest"/></param>
        /// <returns><see cref="DestroyInstancesResponse"/></returns>
        public Task<DestroyInstancesResponse> DestroyInstances(DestroyInstancesRequest req)
        {
            return InternalRequestAsync<DestroyInstancesResponse>(req, "DestroyInstances");
        }

        /// <summary>
        /// <p>销毁实例（批量）。对每个实例启动一个独立的异步销毁流程，流程内部调用云巢执行真实删除；调用成功即返回，实例状态随后收敛为 destroying → destroyed。销毁不可逆，数据按产品规则保留。当前实现注意：不存在的实例会被静默跳过且不报错，若没有任何实例启动销毁流程则返回空 FlowId；不校验实例当前状态，creating 中的实例也可发起销毁；批量时对实例ID排序去重后逐个启动，FlowId 为第一个实际启动成功的销毁流程ID，各实例进度请按 InstanceId 查询</p>
        /// </summary>
        /// <param name="req"><see cref="DestroyInstancesRequest"/></param>
        /// <returns><see cref="DestroyInstancesResponse"/></returns>
        public DestroyInstancesResponse DestroyInstancesSync(DestroyInstancesRequest req)
        {
            return InternalRequestAsync<DestroyInstancesResponse>(req, "DestroyInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>隔离实例（批量）。把运行中的实例置为 isolated，隔离后实例不可访问但资源保留，可调用 ReleaseIsolatedInstances 解隔离。按状态 running 做条件更新：更新成功计入 SuccessInstanceIds；实例不存在、状态不是 running 或数据库报错均计入 FailedInstanceIds</p>
        /// </summary>
        /// <param name="req"><see cref="IsolateInstancesRequest"/></param>
        /// <returns><see cref="IsolateInstancesResponse"/></returns>
        public Task<IsolateInstancesResponse> IsolateInstances(IsolateInstancesRequest req)
        {
            return InternalRequestAsync<IsolateInstancesResponse>(req, "IsolateInstances");
        }

        /// <summary>
        /// <p>隔离实例（批量）。把运行中的实例置为 isolated，隔离后实例不可访问但资源保留，可调用 ReleaseIsolatedInstances 解隔离。按状态 running 做条件更新：更新成功计入 SuccessInstanceIds；实例不存在、状态不是 running 或数据库报错均计入 FailedInstanceIds</p>
        /// </summary>
        /// <param name="req"><see cref="IsolateInstancesRequest"/></param>
        /// <returns><see cref="IsolateInstancesResponse"/></returns>
        public IsolateInstancesResponse IsolateInstancesSync(IsolateInstancesRequest req)
        {
            return InternalRequestAsync<IsolateInstancesResponse>(req, "IsolateInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>修改指定实例下某个数据库账号的密码，修改后旧密码立即失效。内置 root 账号不允许通过本接口改密；账号不存在时返回 ResourceNotFound.Account</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceAccountPasswordRequest"/></param>
        /// <returns><see cref="ModifyInstanceAccountPasswordResponse"/></returns>
        public Task<ModifyInstanceAccountPasswordResponse> ModifyInstanceAccountPassword(ModifyInstanceAccountPasswordRequest req)
        {
            return InternalRequestAsync<ModifyInstanceAccountPasswordResponse>(req, "ModifyInstanceAccountPassword");
        }

        /// <summary>
        /// <p>修改指定实例下某个数据库账号的密码，修改后旧密码立即失效。内置 root 账号不允许通过本接口改密；账号不存在时返回 ResourceNotFound.Account</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceAccountPasswordRequest"/></param>
        /// <returns><see cref="ModifyInstanceAccountPasswordResponse"/></returns>
        public ModifyInstanceAccountPasswordResponse ModifyInstanceAccountPasswordSync(ModifyInstanceAccountPasswordRequest req)
        {
            return InternalRequestAsync<ModifyInstanceAccountPasswordResponse>(req, "ModifyInstanceAccountPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>解隔离实例（批量）。把已隔离（isolated）的实例恢复为 running，恢复后实例重新可访问。按状态 isolated 做条件更新：更新成功计入 SuccessInstanceIds；实例不存在、状态不是 isolated 或数据库报错均计入 FailedInstanceIds</p>
        /// </summary>
        /// <param name="req"><see cref="ReleaseIsolatedInstancesRequest"/></param>
        /// <returns><see cref="ReleaseIsolatedInstancesResponse"/></returns>
        public Task<ReleaseIsolatedInstancesResponse> ReleaseIsolatedInstances(ReleaseIsolatedInstancesRequest req)
        {
            return InternalRequestAsync<ReleaseIsolatedInstancesResponse>(req, "ReleaseIsolatedInstances");
        }

        /// <summary>
        /// <p>解隔离实例（批量）。把已隔离（isolated）的实例恢复为 running，恢复后实例重新可访问。按状态 isolated 做条件更新：更新成功计入 SuccessInstanceIds；实例不存在、状态不是 isolated 或数据库报错均计入 FailedInstanceIds</p>
        /// </summary>
        /// <param name="req"><see cref="ReleaseIsolatedInstancesRequest"/></param>
        /// <returns><see cref="ReleaseIsolatedInstancesResponse"/></returns>
        public ReleaseIsolatedInstancesResponse ReleaseIsolatedInstancesSync(ReleaseIsolatedInstancesRequest req)
        {
            return InternalRequestAsync<ReleaseIsolatedInstancesResponse>(req, "ReleaseIsolatedInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
