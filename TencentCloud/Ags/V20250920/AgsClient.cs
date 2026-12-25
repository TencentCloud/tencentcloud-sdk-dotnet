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

namespace TencentCloud.Ags.V20250920
{

   using System.Threading.Tasks;
   using TencentCloud.Ags.V20250920.Models;

   public class AgsClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "ags.tencentcloudapi.com";
       private const string version = "2025-09-20";
       private const string sdkVersion = "SDK_NET_3.0.1559";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public AgsClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public AgsClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 获取 Deployment 访问 Token
        /// </summary>
        /// <param name="req"><see cref="AcquireDeploymentTokenRequest"/></param>
        /// <returns><see cref="AcquireDeploymentTokenResponse"/></returns>
        public Task<AcquireDeploymentTokenResponse> AcquireDeploymentToken(AcquireDeploymentTokenRequest req)
        {
            return InternalRequestAsync<AcquireDeploymentTokenResponse>(req, "AcquireDeploymentToken");
        }

        /// <summary>
        /// 获取 Deployment 访问 Token
        /// </summary>
        /// <param name="req"><see cref="AcquireDeploymentTokenRequest"/></param>
        /// <returns><see cref="AcquireDeploymentTokenResponse"/></returns>
        public AcquireDeploymentTokenResponse AcquireDeploymentTokenSync(AcquireDeploymentTokenRequest req)
        {
            return InternalRequestAsync<AcquireDeploymentTokenResponse>(req, "AcquireDeploymentToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取访问沙箱工具时所需要使用的访问Token，创建沙箱实例后需调用此接口获取沙箱实例访问Token。
        /// 此Token可用于调用代码沙箱实例执行代码，或浏览器沙箱实例进行浏览器操作等。
        /// </summary>
        /// <param name="req"><see cref="AcquireSandboxInstanceTokenRequest"/></param>
        /// <returns><see cref="AcquireSandboxInstanceTokenResponse"/></returns>
        public Task<AcquireSandboxInstanceTokenResponse> AcquireSandboxInstanceToken(AcquireSandboxInstanceTokenRequest req)
        {
            return InternalRequestAsync<AcquireSandboxInstanceTokenResponse>(req, "AcquireSandboxInstanceToken");
        }

        /// <summary>
        /// 获取访问沙箱工具时所需要使用的访问Token，创建沙箱实例后需调用此接口获取沙箱实例访问Token。
        /// 此Token可用于调用代码沙箱实例执行代码，或浏览器沙箱实例进行浏览器操作等。
        /// </summary>
        /// <param name="req"><see cref="AcquireSandboxInstanceTokenRequest"/></param>
        /// <returns><see cref="AcquireSandboxInstanceTokenResponse"/></returns>
        public AcquireSandboxInstanceTokenResponse AcquireSandboxInstanceTokenSync(AcquireSandboxInstanceTokenRequest req)
        {
            return InternalRequestAsync<AcquireSandboxInstanceTokenResponse>(req, "AcquireSandboxInstanceToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 追加事件。
        /// 
        /// 向指定会话追加一条事件。
        /// </summary>
        /// <param name="req"><see cref="AppendEventRequest"/></param>
        /// <returns><see cref="AppendEventResponse"/></returns>
        public Task<AppendEventResponse> AppendEvent(AppendEventRequest req)
        {
            return InternalRequestAsync<AppendEventResponse>(req, "AppendEvent");
        }

        /// <summary>
        /// 追加事件。
        /// 
        /// 向指定会话追加一条事件。
        /// </summary>
        /// <param name="req"><see cref="AppendEventRequest"/></param>
        /// <returns><see cref="AppendEventResponse"/></returns>
        public AppendEventResponse AppendEventSync(AppendEventRequest req)
        {
            return InternalRequestAsync<AppendEventResponse>(req, "AppendEvent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过 Version 审批：PENDING_APPROVAL → APPROVED。Comment 必填。
        /// </summary>
        /// <param name="req"><see cref="ApproveRegistryRecordRequest"/></param>
        /// <returns><see cref="ApproveRegistryRecordResponse"/></returns>
        public Task<ApproveRegistryRecordResponse> ApproveRegistryRecord(ApproveRegistryRecordRequest req)
        {
            return InternalRequestAsync<ApproveRegistryRecordResponse>(req, "ApproveRegistryRecord");
        }

        /// <summary>
        /// 通过 Version 审批：PENDING_APPROVAL → APPROVED。Comment 必填。
        /// </summary>
        /// <param name="req"><see cref="ApproveRegistryRecordRequest"/></param>
        /// <returns><see cref="ApproveRegistryRecordResponse"/></returns>
        public ApproveRegistryRecordResponse ApproveRegistryRecordSync(ApproveRegistryRecordRequest req)
        {
            return InternalRequestAsync<ApproveRegistryRecordResponse>(req, "ApproveRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// PREPARING/PENDING_APPROVAL → CANCELED。Comment 必填。
        /// </summary>
        /// <param name="req"><see cref="CancelRegistryRecordRequest"/></param>
        /// <returns><see cref="CancelRegistryRecordResponse"/></returns>
        public Task<CancelRegistryRecordResponse> CancelRegistryRecord(CancelRegistryRecordRequest req)
        {
            return InternalRequestAsync<CancelRegistryRecordResponse>(req, "CancelRegistryRecord");
        }

        /// <summary>
        /// PREPARING/PENDING_APPROVAL → CANCELED。Comment 必填。
        /// </summary>
        /// <param name="req"><see cref="CancelRegistryRecordRequest"/></param>
        /// <returns><see cref="CancelRegistryRecordResponse"/></returns>
        public CancelRegistryRecordResponse CancelRegistryRecordSync(CancelRegistryRecordRequest req)
        {
            return InternalRequestAsync<CancelRegistryRecordResponse>(req, "CancelRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建新的API密钥，用于调用Agent Sandbox接口。相较于腾讯云Secret ID Secret Key支持调用所有接口使用，仅有部分接口支持使用API密钥调用。
        /// </summary>
        /// <param name="req"><see cref="CreateAPIKeyRequest"/></param>
        /// <returns><see cref="CreateAPIKeyResponse"/></returns>
        public Task<CreateAPIKeyResponse> CreateAPIKey(CreateAPIKeyRequest req)
        {
            return InternalRequestAsync<CreateAPIKeyResponse>(req, "CreateAPIKey");
        }

        /// <summary>
        /// 创建新的API密钥，用于调用Agent Sandbox接口。相较于腾讯云Secret ID Secret Key支持调用所有接口使用，仅有部分接口支持使用API密钥调用。
        /// </summary>
        /// <param name="req"><see cref="CreateAPIKeyRequest"/></param>
        /// <returns><see cref="CreateAPIKeyResponse"/></returns>
        public CreateAPIKeyResponse CreateAPIKeySync(CreateAPIKeyRequest req)
        {
            return InternalRequestAsync<CreateAPIKeyResponse>(req, "CreateAPIKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 Deployment
        /// </summary>
        /// <param name="req"><see cref="CreateDeploymentRequest"/></param>
        /// <returns><see cref="CreateDeploymentResponse"/></returns>
        public Task<CreateDeploymentResponse> CreateDeployment(CreateDeploymentRequest req)
        {
            return InternalRequestAsync<CreateDeploymentResponse>(req, "CreateDeployment");
        }

        /// <summary>
        /// 创建 Deployment
        /// </summary>
        /// <param name="req"><see cref="CreateDeploymentRequest"/></param>
        /// <returns><see cref="CreateDeploymentResponse"/></returns>
        public CreateDeploymentResponse CreateDeploymentSync(CreateDeploymentRequest req)
        {
            return InternalRequestAsync<CreateDeploymentResponse>(req, "CreateDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建镜像预热自动清理策略
        /// </summary>
        /// <param name="req"><see cref="CreatePreCacheImageCleanupPolicyRequest"/></param>
        /// <returns><see cref="CreatePreCacheImageCleanupPolicyResponse"/></returns>
        public Task<CreatePreCacheImageCleanupPolicyResponse> CreatePreCacheImageCleanupPolicy(CreatePreCacheImageCleanupPolicyRequest req)
        {
            return InternalRequestAsync<CreatePreCacheImageCleanupPolicyResponse>(req, "CreatePreCacheImageCleanupPolicy");
        }

        /// <summary>
        /// 创建镜像预热自动清理策略
        /// </summary>
        /// <param name="req"><see cref="CreatePreCacheImageCleanupPolicyRequest"/></param>
        /// <returns><see cref="CreatePreCacheImageCleanupPolicyResponse"/></returns>
        public CreatePreCacheImageCleanupPolicyResponse CreatePreCacheImageCleanupPolicySync(CreatePreCacheImageCleanupPolicyRequest req)
        {
            return InternalRequestAsync<CreatePreCacheImageCleanupPolicyResponse>(req, "CreatePreCacheImageCleanupPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建普通镜像或镜像卷预热任务。默认预热普通镜像，预热镜像卷请将 PreCacheType 设为 image_volume。请求成功表示任务已受理，可使用返回的 PreCacheImageId 查询预热进度。
        /// </summary>
        /// <param name="req"><see cref="CreatePreCacheImageTaskRequest"/></param>
        /// <returns><see cref="CreatePreCacheImageTaskResponse"/></returns>
        public Task<CreatePreCacheImageTaskResponse> CreatePreCacheImageTask(CreatePreCacheImageTaskRequest req)
        {
            return InternalRequestAsync<CreatePreCacheImageTaskResponse>(req, "CreatePreCacheImageTask");
        }

        /// <summary>
        /// 创建普通镜像或镜像卷预热任务。默认预热普通镜像，预热镜像卷请将 PreCacheType 设为 image_volume。请求成功表示任务已受理，可使用返回的 PreCacheImageId 查询预热进度。
        /// </summary>
        /// <param name="req"><see cref="CreatePreCacheImageTaskRequest"/></param>
        /// <returns><see cref="CreatePreCacheImageTaskResponse"/></returns>
        public CreatePreCacheImageTaskResponse CreatePreCacheImageTaskSync(CreatePreCacheImageTaskRequest req)
        {
            return InternalRequestAsync<CreatePreCacheImageTaskResponse>(req, "CreatePreCacheImageTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 Agent Registry（注册中心）。
        /// </summary>
        /// <param name="req"><see cref="CreateRegistryRequest"/></param>
        /// <returns><see cref="CreateRegistryResponse"/></returns>
        public Task<CreateRegistryResponse> CreateRegistry(CreateRegistryRequest req)
        {
            return InternalRequestAsync<CreateRegistryResponse>(req, "CreateRegistry");
        }

        /// <summary>
        /// 创建 Agent Registry（注册中心）。
        /// </summary>
        /// <param name="req"><see cref="CreateRegistryRequest"/></param>
        /// <returns><see cref="CreateRegistryResponse"/></returns>
        public CreateRegistryResponse CreateRegistrySync(CreateRegistryRequest req)
        {
            return InternalRequestAsync<CreateRegistryResponse>(req, "CreateRegistry")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 统一创建 Registry Record（含 revision 1）。MCPSource / AgentSource / SkillSource / CustomDescriptors / FileSource 五选一，必须与 DescriptorType 对应。PLUGIN 使用 FileSource.Type=FILE 上传通用文件，Registry 不校验插件内容格式和语义，运行端负责解析和加载。SupportedHarnessVersions 为该版本支持的 HarnessVersionReference 对象列表，每项同时包含 HarnessEngine 和 HarnessEngineVersion，原样使用 DescribeHarnessEngineList 返回的选项；Metadata 为 Name/Value 字符串数组，Name 非空、小写且唯一，服务内部保存 map[string]string；两项属性省略时均保存空列表，不继承其他版本。不接受 RecordId 或 ChangeLog；同名 Record 返回冲突，不隐式追加 Version。追加 Version 请使用 UpdateRegistryRecord。
        /// </summary>
        /// <param name="req"><see cref="CreateRegistryRecordRequest"/></param>
        /// <returns><see cref="CreateRegistryRecordResponse"/></returns>
        public Task<CreateRegistryRecordResponse> CreateRegistryRecord(CreateRegistryRecordRequest req)
        {
            return InternalRequestAsync<CreateRegistryRecordResponse>(req, "CreateRegistryRecord");
        }

        /// <summary>
        /// 统一创建 Registry Record（含 revision 1）。MCPSource / AgentSource / SkillSource / CustomDescriptors / FileSource 五选一，必须与 DescriptorType 对应。PLUGIN 使用 FileSource.Type=FILE 上传通用文件，Registry 不校验插件内容格式和语义，运行端负责解析和加载。SupportedHarnessVersions 为该版本支持的 HarnessVersionReference 对象列表，每项同时包含 HarnessEngine 和 HarnessEngineVersion，原样使用 DescribeHarnessEngineList 返回的选项；Metadata 为 Name/Value 字符串数组，Name 非空、小写且唯一，服务内部保存 map[string]string；两项属性省略时均保存空列表，不继承其他版本。不接受 RecordId 或 ChangeLog；同名 Record 返回冲突，不隐式追加 Version。追加 Version 请使用 UpdateRegistryRecord。
        /// </summary>
        /// <param name="req"><see cref="CreateRegistryRecordRequest"/></param>
        /// <returns><see cref="CreateRegistryRecordResponse"/></returns>
        public CreateRegistryRecordResponse CreateRegistryRecordSync(CreateRegistryRecordRequest req)
        {
            return InternalRequestAsync<CreateRegistryRecordResponse>(req, "CreateRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建沙箱快照
        /// 该接口属于 Runtime Snapshot API ，当前为预览版本（Beta）。接口后续可能发生不兼容变更或被弃用，不保证向后兼容。接入方需关注后续版本及变更说明，并根据需要调整调用代码。
        /// </summary>
        /// <param name="req"><see cref="CreateSandboxSnapshotRequest"/></param>
        /// <returns><see cref="CreateSandboxSnapshotResponse"/></returns>
        public Task<CreateSandboxSnapshotResponse> CreateSandboxSnapshot(CreateSandboxSnapshotRequest req)
        {
            return InternalRequestAsync<CreateSandboxSnapshotResponse>(req, "CreateSandboxSnapshot");
        }

        /// <summary>
        /// 创建沙箱快照
        /// 该接口属于 Runtime Snapshot API ，当前为预览版本（Beta）。接口后续可能发生不兼容变更或被弃用，不保证向后兼容。接入方需关注后续版本及变更说明，并根据需要调整调用代码。
        /// </summary>
        /// <param name="req"><see cref="CreateSandboxSnapshotRequest"/></param>
        /// <returns><see cref="CreateSandboxSnapshotResponse"/></returns>
        public CreateSandboxSnapshotResponse CreateSandboxSnapshotSync(CreateSandboxSnapshotRequest req)
        {
            return InternalRequestAsync<CreateSandboxSnapshotResponse>(req, "CreateSandboxSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建沙箱工具
        /// </summary>
        /// <param name="req"><see cref="CreateSandboxToolRequest"/></param>
        /// <returns><see cref="CreateSandboxToolResponse"/></returns>
        public Task<CreateSandboxToolResponse> CreateSandboxTool(CreateSandboxToolRequest req)
        {
            return InternalRequestAsync<CreateSandboxToolResponse>(req, "CreateSandboxTool");
        }

        /// <summary>
        /// 创建沙箱工具
        /// </summary>
        /// <param name="req"><see cref="CreateSandboxToolRequest"/></param>
        /// <returns><see cref="CreateSandboxToolResponse"/></returns>
        public CreateSandboxToolResponse CreateSandboxToolSync(CreateSandboxToolRequest req)
        {
            return InternalRequestAsync<CreateSandboxToolResponse>(req, "CreateSandboxTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建会话。
        /// 
        /// 为指定 Agent 和用户创建会话，创建成功后返回会话信息。
        /// </summary>
        /// <param name="req"><see cref="CreateSessionRequest"/></param>
        /// <returns><see cref="CreateSessionResponse"/></returns>
        public Task<CreateSessionResponse> CreateSession(CreateSessionRequest req)
        {
            return InternalRequestAsync<CreateSessionResponse>(req, "CreateSession");
        }

        /// <summary>
        /// 创建会话。
        /// 
        /// 为指定 Agent 和用户创建会话，创建成功后返回会话信息。
        /// </summary>
        /// <param name="req"><see cref="CreateSessionRequest"/></param>
        /// <returns><see cref="CreateSessionResponse"/></returns>
        public CreateSessionResponse CreateSessionSync(CreateSessionRequest req)
        {
            return InternalRequestAsync<CreateSessionResponse>(req, "CreateSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建会话空间。
        /// 为当前应用在指定地域创建会话空间，创建成功后返回会话空间信息。会话空间用于隔离不同业务场景下的用户、会话、事件及状态数据。
        /// </summary>
        /// <param name="req"><see cref="CreateSessionSpaceRequest"/></param>
        /// <returns><see cref="CreateSessionSpaceResponse"/></returns>
        public Task<CreateSessionSpaceResponse> CreateSessionSpace(CreateSessionSpaceRequest req)
        {
            return InternalRequestAsync<CreateSessionSpaceResponse>(req, "CreateSessionSpace");
        }

        /// <summary>
        /// 创建会话空间。
        /// 为当前应用在指定地域创建会话空间，创建成功后返回会话空间信息。会话空间用于隔离不同业务场景下的用户、会话、事件及状态数据。
        /// </summary>
        /// <param name="req"><see cref="CreateSessionSpaceRequest"/></param>
        /// <returns><see cref="CreateSessionSpaceResponse"/></returns>
        public CreateSessionSpaceResponse CreateSessionSpaceSync(CreateSessionSpaceRequest req)
        {
            return InternalRequestAsync<CreateSessionSpaceResponse>(req, "CreateSessionSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 Volume
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeRequest"/></param>
        /// <returns><see cref="CreateVolumeResponse"/></returns>
        public Task<CreateVolumeResponse> CreateVolume(CreateVolumeRequest req)
        {
            return InternalRequestAsync<CreateVolumeResponse>(req, "CreateVolume");
        }

        /// <summary>
        /// 创建 Volume
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeRequest"/></param>
        /// <returns><see cref="CreateVolumeResponse"/></returns>
        public CreateVolumeResponse CreateVolumeSync(CreateVolumeRequest req)
        {
            return InternalRequestAsync<CreateVolumeResponse>(req, "CreateVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 VolumeTemplate
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeTemplateRequest"/></param>
        /// <returns><see cref="CreateVolumeTemplateResponse"/></returns>
        public Task<CreateVolumeTemplateResponse> CreateVolumeTemplate(CreateVolumeTemplateRequest req)
        {
            return InternalRequestAsync<CreateVolumeTemplateResponse>(req, "CreateVolumeTemplate");
        }

        /// <summary>
        /// 创建 VolumeTemplate
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeTemplateRequest"/></param>
        /// <returns><see cref="CreateVolumeTemplateResponse"/></returns>
        public CreateVolumeTemplateResponse CreateVolumeTemplateSync(CreateVolumeTemplateRequest req)
        {
            return InternalRequestAsync<CreateVolumeTemplateResponse>(req, "CreateVolumeTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除API密钥。注意区别于腾讯云Secret ID Secret Key，本接口删除的是Agent Sandbox专用API key。
        /// </summary>
        /// <param name="req"><see cref="DeleteAPIKeyRequest"/></param>
        /// <returns><see cref="DeleteAPIKeyResponse"/></returns>
        public Task<DeleteAPIKeyResponse> DeleteAPIKey(DeleteAPIKeyRequest req)
        {
            return InternalRequestAsync<DeleteAPIKeyResponse>(req, "DeleteAPIKey");
        }

        /// <summary>
        /// 删除API密钥。注意区别于腾讯云Secret ID Secret Key，本接口删除的是Agent Sandbox专用API key。
        /// </summary>
        /// <param name="req"><see cref="DeleteAPIKeyRequest"/></param>
        /// <returns><see cref="DeleteAPIKeyResponse"/></returns>
        public DeleteAPIKeyResponse DeleteAPIKeySync(DeleteAPIKeyRequest req)
        {
            return InternalRequestAsync<DeleteAPIKeyResponse>(req, "DeleteAPIKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 Deployment
        /// </summary>
        /// <param name="req"><see cref="DeleteDeploymentRequest"/></param>
        /// <returns><see cref="DeleteDeploymentResponse"/></returns>
        public Task<DeleteDeploymentResponse> DeleteDeployment(DeleteDeploymentRequest req)
        {
            return InternalRequestAsync<DeleteDeploymentResponse>(req, "DeleteDeployment");
        }

        /// <summary>
        /// 删除 Deployment
        /// </summary>
        /// <param name="req"><see cref="DeleteDeploymentRequest"/></param>
        /// <returns><see cref="DeleteDeploymentResponse"/></returns>
        public DeleteDeploymentResponse DeleteDeploymentSync(DeleteDeploymentRequest req)
        {
            return InternalRequestAsync<DeleteDeploymentResponse>(req, "DeleteDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 同步删除当前租户的空 GPU 资源组。资源组内不能存在交付中、已生效、已隔离、销毁中或其他未完成清理的 GPU 实例，也不能有剩余占用绑定或未删除的关联沙箱工具，否则返回 ResourceInUse。已销毁或补偿清理完成的历史记录不阻止删除。同租户重复删除已删除的资源组返回成功；资源组不存在或不属于当前租户时返回 ResourceNotFound。本接口仅软删除资源组，不执行退订退款、停止沙箱或释放底层 VM，历史计费记录保留。
        /// </summary>
        /// <param name="req"><see cref="DeleteGPUResourceGroupRequest"/></param>
        /// <returns><see cref="DeleteGPUResourceGroupResponse"/></returns>
        public Task<DeleteGPUResourceGroupResponse> DeleteGPUResourceGroup(DeleteGPUResourceGroupRequest req)
        {
            return InternalRequestAsync<DeleteGPUResourceGroupResponse>(req, "DeleteGPUResourceGroup");
        }

        /// <summary>
        /// 同步删除当前租户的空 GPU 资源组。资源组内不能存在交付中、已生效、已隔离、销毁中或其他未完成清理的 GPU 实例，也不能有剩余占用绑定或未删除的关联沙箱工具，否则返回 ResourceInUse。已销毁或补偿清理完成的历史记录不阻止删除。同租户重复删除已删除的资源组返回成功；资源组不存在或不属于当前租户时返回 ResourceNotFound。本接口仅软删除资源组，不执行退订退款、停止沙箱或释放底层 VM，历史计费记录保留。
        /// </summary>
        /// <param name="req"><see cref="DeleteGPUResourceGroupRequest"/></param>
        /// <returns><see cref="DeleteGPUResourceGroupResponse"/></returns>
        public DeleteGPUResourceGroupResponse DeleteGPUResourceGroupSync(DeleteGPUResourceGroupRequest req)
        {
            return InternalRequestAsync<DeleteGPUResourceGroupResponse>(req, "DeleteGPUResourceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除当前账号的普通镜像预热记录或卸载镜像卷。卸载镜像卷时，请将 PreCacheType 设为 image_volume，并指定卷 ID 或完整的镜像地址、摘要和仓库类型。被工具、实例或模板引用的卷不能卸载。卸载仅移除预热记录，保留底层镜像卷。
        /// </summary>
        /// <param name="req"><see cref="DeletePreCacheImageRequest"/></param>
        /// <returns><see cref="DeletePreCacheImageResponse"/></returns>
        public Task<DeletePreCacheImageResponse> DeletePreCacheImage(DeletePreCacheImageRequest req)
        {
            return InternalRequestAsync<DeletePreCacheImageResponse>(req, "DeletePreCacheImage");
        }

        /// <summary>
        /// 删除当前账号的普通镜像预热记录或卸载镜像卷。卸载镜像卷时，请将 PreCacheType 设为 image_volume，并指定卷 ID 或完整的镜像地址、摘要和仓库类型。被工具、实例或模板引用的卷不能卸载。卸载仅移除预热记录，保留底层镜像卷。
        /// </summary>
        /// <param name="req"><see cref="DeletePreCacheImageRequest"/></param>
        /// <returns><see cref="DeletePreCacheImageResponse"/></returns>
        public DeletePreCacheImageResponse DeletePreCacheImageSync(DeletePreCacheImageRequest req)
        {
            return InternalRequestAsync<DeletePreCacheImageResponse>(req, "DeletePreCacheImage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除镜像预热自动卸载策略
        /// </summary>
        /// <param name="req"><see cref="DeletePreCacheImageCleanupPolicyRequest"/></param>
        /// <returns><see cref="DeletePreCacheImageCleanupPolicyResponse"/></returns>
        public Task<DeletePreCacheImageCleanupPolicyResponse> DeletePreCacheImageCleanupPolicy(DeletePreCacheImageCleanupPolicyRequest req)
        {
            return InternalRequestAsync<DeletePreCacheImageCleanupPolicyResponse>(req, "DeletePreCacheImageCleanupPolicy");
        }

        /// <summary>
        /// 删除镜像预热自动卸载策略
        /// </summary>
        /// <param name="req"><see cref="DeletePreCacheImageCleanupPolicyRequest"/></param>
        /// <returns><see cref="DeletePreCacheImageCleanupPolicyResponse"/></returns>
        public DeletePreCacheImageCleanupPolicyResponse DeletePreCacheImageCleanupPolicySync(DeletePreCacheImageCleanupPolicyRequest req)
        {
            return InternalRequestAsync<DeletePreCacheImageCleanupPolicyResponse>(req, "DeletePreCacheImageCleanupPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 Registry。
        /// </summary>
        /// <param name="req"><see cref="DeleteRegistryRequest"/></param>
        /// <returns><see cref="DeleteRegistryResponse"/></returns>
        public Task<DeleteRegistryResponse> DeleteRegistry(DeleteRegistryRequest req)
        {
            return InternalRequestAsync<DeleteRegistryResponse>(req, "DeleteRegistry");
        }

        /// <summary>
        /// 删除 Registry。
        /// </summary>
        /// <param name="req"><see cref="DeleteRegistryRequest"/></param>
        /// <returns><see cref="DeleteRegistryResponse"/></returns>
        public DeleteRegistryResponse DeleteRegistrySync(DeleteRegistryRequest req)
        {
            return InternalRequestAsync<DeleteRegistryResponse>(req, "DeleteRegistry")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 Registry Record 或指定 Version。省略 VersionId 时对整个 Record 进行软删除；传入 VersionId 时只删除指定 Version（Stable 指向的 Version 不允许删除；仅剩一个 Approved Version 时不允许删除）。取代原 DeleteRegistryRecordVersion。
        /// </summary>
        /// <param name="req"><see cref="DeleteRegistryRecordRequest"/></param>
        /// <returns><see cref="DeleteRegistryRecordResponse"/></returns>
        public Task<DeleteRegistryRecordResponse> DeleteRegistryRecord(DeleteRegistryRecordRequest req)
        {
            return InternalRequestAsync<DeleteRegistryRecordResponse>(req, "DeleteRegistryRecord");
        }

        /// <summary>
        /// 删除 Registry Record 或指定 Version。省略 VersionId 时对整个 Record 进行软删除；传入 VersionId 时只删除指定 Version（Stable 指向的 Version 不允许删除；仅剩一个 Approved Version 时不允许删除）。取代原 DeleteRegistryRecordVersion。
        /// </summary>
        /// <param name="req"><see cref="DeleteRegistryRecordRequest"/></param>
        /// <returns><see cref="DeleteRegistryRecordResponse"/></returns>
        public DeleteRegistryRecordResponse DeleteRegistryRecordSync(DeleteRegistryRecordRequest req)
        {
            return InternalRequestAsync<DeleteRegistryRecordResponse>(req, "DeleteRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除沙箱快照
        /// 该接口属于 Runtime Snapshot API ，当前为预览版本（Beta）。接口后续可能发生不兼容变更或被弃用，不保证向后兼容。接入方需关注后续版本及变更说明，并根据需要调整调用代码。
        /// </summary>
        /// <param name="req"><see cref="DeleteSandboxSnapshotRequest"/></param>
        /// <returns><see cref="DeleteSandboxSnapshotResponse"/></returns>
        public Task<DeleteSandboxSnapshotResponse> DeleteSandboxSnapshot(DeleteSandboxSnapshotRequest req)
        {
            return InternalRequestAsync<DeleteSandboxSnapshotResponse>(req, "DeleteSandboxSnapshot");
        }

        /// <summary>
        /// 删除沙箱快照
        /// 该接口属于 Runtime Snapshot API ，当前为预览版本（Beta）。接口后续可能发生不兼容变更或被弃用，不保证向后兼容。接入方需关注后续版本及变更说明，并根据需要调整调用代码。
        /// </summary>
        /// <param name="req"><see cref="DeleteSandboxSnapshotRequest"/></param>
        /// <returns><see cref="DeleteSandboxSnapshotResponse"/></returns>
        public DeleteSandboxSnapshotResponse DeleteSandboxSnapshotSync(DeleteSandboxSnapshotRequest req)
        {
            return InternalRequestAsync<DeleteSandboxSnapshotResponse>(req, "DeleteSandboxSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除沙箱工具
        /// </summary>
        /// <param name="req"><see cref="DeleteSandboxToolRequest"/></param>
        /// <returns><see cref="DeleteSandboxToolResponse"/></returns>
        public Task<DeleteSandboxToolResponse> DeleteSandboxTool(DeleteSandboxToolRequest req)
        {
            return InternalRequestAsync<DeleteSandboxToolResponse>(req, "DeleteSandboxTool");
        }

        /// <summary>
        /// 删除沙箱工具
        /// </summary>
        /// <param name="req"><see cref="DeleteSandboxToolRequest"/></param>
        /// <returns><see cref="DeleteSandboxToolResponse"/></returns>
        public DeleteSandboxToolResponse DeleteSandboxToolSync(DeleteSandboxToolRequest req)
        {
            return InternalRequestAsync<DeleteSandboxToolResponse>(req, "DeleteSandboxTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="req"><see cref="DeleteSessionRequest"/></param>
        /// <returns><see cref="DeleteSessionResponse"/></returns>
        public Task<DeleteSessionResponse> DeleteSession(DeleteSessionRequest req)
        {
            return InternalRequestAsync<DeleteSessionResponse>(req, "DeleteSession");
        }

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="req"><see cref="DeleteSessionRequest"/></param>
        /// <returns><see cref="DeleteSessionResponse"/></returns>
        public DeleteSessionResponse DeleteSessionSync(DeleteSessionRequest req)
        {
            return InternalRequestAsync<DeleteSessionResponse>(req, "DeleteSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除会话空间。
        /// 删除指定的会话空间。仅允许删除不包含会话、事件或用户状态数据的非默认会话空间；系统默认会话空间不能删除。删除成功后不再返回会话空间信息。
        /// </summary>
        /// <param name="req"><see cref="DeleteSessionSpaceRequest"/></param>
        /// <returns><see cref="DeleteSessionSpaceResponse"/></returns>
        public Task<DeleteSessionSpaceResponse> DeleteSessionSpace(DeleteSessionSpaceRequest req)
        {
            return InternalRequestAsync<DeleteSessionSpaceResponse>(req, "DeleteSessionSpace");
        }

        /// <summary>
        /// 删除会话空间。
        /// 删除指定的会话空间。仅允许删除不包含会话、事件或用户状态数据的非默认会话空间；系统默认会话空间不能删除。删除成功后不再返回会话空间信息。
        /// </summary>
        /// <param name="req"><see cref="DeleteSessionSpaceRequest"/></param>
        /// <returns><see cref="DeleteSessionSpaceResponse"/></returns>
        public DeleteSessionSpaceResponse DeleteSessionSpaceSync(DeleteSessionSpaceRequest req)
        {
            return InternalRequestAsync<DeleteSessionSpaceResponse>(req, "DeleteSessionSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 Volume
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeRequest"/></param>
        /// <returns><see cref="DeleteVolumeResponse"/></returns>
        public Task<DeleteVolumeResponse> DeleteVolume(DeleteVolumeRequest req)
        {
            return InternalRequestAsync<DeleteVolumeResponse>(req, "DeleteVolume");
        }

        /// <summary>
        /// 删除 Volume
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeRequest"/></param>
        /// <returns><see cref="DeleteVolumeResponse"/></returns>
        public DeleteVolumeResponse DeleteVolumeSync(DeleteVolumeRequest req)
        {
            return InternalRequestAsync<DeleteVolumeResponse>(req, "DeleteVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 VolumeTemplate
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeTemplateRequest"/></param>
        /// <returns><see cref="DeleteVolumeTemplateResponse"/></returns>
        public Task<DeleteVolumeTemplateResponse> DeleteVolumeTemplate(DeleteVolumeTemplateRequest req)
        {
            return InternalRequestAsync<DeleteVolumeTemplateResponse>(req, "DeleteVolumeTemplate");
        }

        /// <summary>
        /// 删除 VolumeTemplate
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeTemplateRequest"/></param>
        /// <returns><see cref="DeleteVolumeTemplateResponse"/></returns>
        public DeleteVolumeTemplateResponse DeleteVolumeTemplateSync(DeleteVolumeTemplateRequest req)
        {
            return InternalRequestAsync<DeleteVolumeTemplateResponse>(req, "DeleteVolumeTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取API密钥列表，包含API密钥简略信息，包含名称、创建时间等。
        /// </summary>
        /// <param name="req"><see cref="DescribeAPIKeyListRequest"/></param>
        /// <returns><see cref="DescribeAPIKeyListResponse"/></returns>
        public Task<DescribeAPIKeyListResponse> DescribeAPIKeyList(DescribeAPIKeyListRequest req)
        {
            return InternalRequestAsync<DescribeAPIKeyListResponse>(req, "DescribeAPIKeyList");
        }

        /// <summary>
        /// 获取API密钥列表，包含API密钥简略信息，包含名称、创建时间等。
        /// </summary>
        /// <param name="req"><see cref="DescribeAPIKeyListRequest"/></param>
        /// <returns><see cref="DescribeAPIKeyListResponse"/></returns>
        public DescribeAPIKeyListResponse DescribeAPIKeyListSync(DescribeAPIKeyListRequest req)
        {
            return InternalRequestAsync<DescribeAPIKeyListResponse>(req, "DescribeAPIKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通用异步任务查询接口，用于查询指定异步任务的相关信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAsyncTaskRequest"/></param>
        /// <returns><see cref="DescribeAsyncTaskResponse"/></returns>
        public Task<DescribeAsyncTaskResponse> DescribeAsyncTask(DescribeAsyncTaskRequest req)
        {
            return InternalRequestAsync<DescribeAsyncTaskResponse>(req, "DescribeAsyncTask");
        }

        /// <summary>
        /// 通用异步任务查询接口，用于查询指定异步任务的相关信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAsyncTaskRequest"/></param>
        /// <returns><see cref="DescribeAsyncTaskResponse"/></returns>
        public DescribeAsyncTaskResponse DescribeAsyncTaskSync(DescribeAsyncTaskRequest req)
        {
            return InternalRequestAsync<DescribeAsyncTaskResponse>(req, "DescribeAsyncTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 Deployment 信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentRequest"/></param>
        /// <returns><see cref="DescribeDeploymentResponse"/></returns>
        public Task<DescribeDeploymentResponse> DescribeDeployment(DescribeDeploymentRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentResponse>(req, "DescribeDeployment");
        }

        /// <summary>
        /// 查询 Deployment 信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentRequest"/></param>
        /// <returns><see cref="DescribeDeploymentResponse"/></returns>
        public DescribeDeploymentResponse DescribeDeploymentSync(DescribeDeploymentRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentResponse>(req, "DescribeDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 Deployment 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentListRequest"/></param>
        /// <returns><see cref="DescribeDeploymentListResponse"/></returns>
        public Task<DescribeDeploymentListResponse> DescribeDeploymentList(DescribeDeploymentListRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentListResponse>(req, "DescribeDeploymentList");
        }

        /// <summary>
        /// 查询 Deployment 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentListRequest"/></param>
        /// <returns><see cref="DescribeDeploymentListResponse"/></returns>
        public DescribeDeploymentListResponse DescribeDeploymentListSync(DescribeDeploymentListRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentListResponse>(req, "DescribeDeploymentList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询当前账号在指定地域的事件列表，支持按事件来源、资源对象、事件类型、事件级别及时间范围等条件筛选，并支持分页和时间排序。默认查询最近 1 小时的事件，支持查询最近 7 天内的事件。
        /// </summary>
        /// <param name="req"><see cref="DescribeEventCenterEventsRequest"/></param>
        /// <returns><see cref="DescribeEventCenterEventsResponse"/></returns>
        public Task<DescribeEventCenterEventsResponse> DescribeEventCenterEvents(DescribeEventCenterEventsRequest req)
        {
            return InternalRequestAsync<DescribeEventCenterEventsResponse>(req, "DescribeEventCenterEvents");
        }

        /// <summary>
        /// 本接口用于查询当前账号在指定地域的事件列表，支持按事件来源、资源对象、事件类型、事件级别及时间范围等条件筛选，并支持分页和时间排序。默认查询最近 1 小时的事件，支持查询最近 7 天内的事件。
        /// </summary>
        /// <param name="req"><see cref="DescribeEventCenterEventsRequest"/></param>
        /// <returns><see cref="DescribeEventCenterEventsResponse"/></returns>
        public DescribeEventCenterEventsResponse DescribeEventCenterEventsSync(DescribeEventCenterEventsRequest req)
        {
            return InternalRequestAsync<DescribeEventCenterEventsResponse>(req, "DescribeEventCenterEvents")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询事件列表。
        /// 
        /// 查询指定会话的事件流，支持按作者和起始时间筛选。
        /// </summary>
        /// <param name="req"><see cref="DescribeEventsRequest"/></param>
        /// <returns><see cref="DescribeEventsResponse"/></returns>
        public Task<DescribeEventsResponse> DescribeEvents(DescribeEventsRequest req)
        {
            return InternalRequestAsync<DescribeEventsResponse>(req, "DescribeEvents");
        }

        /// <summary>
        /// 查询事件列表。
        /// 
        /// 查询指定会话的事件流，支持按作者和起始时间筛选。
        /// </summary>
        /// <param name="req"><see cref="DescribeEventsRequest"/></param>
        /// <returns><see cref="DescribeEventsResponse"/></returns>
        public DescribeEventsResponse DescribeEventsSync(DescribeEventsRequest req)
        {
            return InternalRequestAsync<DescribeEventsResponse>(req, "DescribeEvents")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前地域、当前租户的 GPU 资源组及统计。通过 resource-group-id 精确过滤可查询组详情，仍返回数组；无匹配项返回空数组。资源组可以为空，商业期限和续费标记逐台保存。
        /// </summary>
        /// <param name="req"><see cref="DescribeGPUResourceGroupsRequest"/></param>
        /// <returns><see cref="DescribeGPUResourceGroupsResponse"/></returns>
        public Task<DescribeGPUResourceGroupsResponse> DescribeGPUResourceGroups(DescribeGPUResourceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeGPUResourceGroupsResponse>(req, "DescribeGPUResourceGroups");
        }

        /// <summary>
        /// 查询当前地域、当前租户的 GPU 资源组及统计。通过 resource-group-id 精确过滤可查询组详情，仍返回数组；无匹配项返回空数组。资源组可以为空，商业期限和续费标记逐台保存。
        /// </summary>
        /// <param name="req"><see cref="DescribeGPUResourceGroupsRequest"/></param>
        /// <returns><see cref="DescribeGPUResourceGroupsResponse"/></returns>
        public DescribeGPUResourceGroupsResponse DescribeGPUResourceGroupsSync(DescribeGPUResourceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeGPUResourceGroupsResponse>(req, "DescribeGPUResourceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前地域可售 GPU 规格与当前租户可购买额度。GPUType、CPU、Memory、GPUNum 必须同时提供或同时省略；精确过滤时按四项匹配。不返回底层机型、资源池或计费标签。总显存为单台全部 GPU 的显存之和。
        /// </summary>
        /// <param name="req"><see cref="DescribeGPUResourceSpecsRequest"/></param>
        /// <returns><see cref="DescribeGPUResourceSpecsResponse"/></returns>
        public Task<DescribeGPUResourceSpecsResponse> DescribeGPUResourceSpecs(DescribeGPUResourceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeGPUResourceSpecsResponse>(req, "DescribeGPUResourceSpecs");
        }

        /// <summary>
        /// 查询当前地域可售 GPU 规格与当前租户可购买额度。GPUType、CPU、Memory、GPUNum 必须同时提供或同时省略；精确过滤时按四项匹配。不返回底层机型、资源池或计费标签。总显存为单台全部 GPU 的显存之和。
        /// </summary>
        /// <param name="req"><see cref="DescribeGPUResourceSpecsRequest"/></param>
        /// <returns><see cref="DescribeGPUResourceSpecsResponse"/></returns>
        public DescribeGPUResourceSpecsResponse DescribeGPUResourceSpecsSync(DescribeGPUResourceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeGPUResourceSpecsResponse>(req, "DescribeGPUResourceSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前地域、当前租户的逐台 GPU 商业资源及占用状态。仅展示当前资源，不展示已销毁或补偿完成的失败资源；先筛选（含占用状态）再统计和分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeGPUResourcesRequest"/></param>
        /// <returns><see cref="DescribeGPUResourcesResponse"/></returns>
        public Task<DescribeGPUResourcesResponse> DescribeGPUResources(DescribeGPUResourcesRequest req)
        {
            return InternalRequestAsync<DescribeGPUResourcesResponse>(req, "DescribeGPUResources");
        }

        /// <summary>
        /// 查询当前地域、当前租户的逐台 GPU 商业资源及占用状态。仅展示当前资源，不展示已销毁或补偿完成的失败资源；先筛选（含占用状态）再统计和分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeGPUResourcesRequest"/></param>
        /// <returns><see cref="DescribeGPUResourcesResponse"/></returns>
        public DescribeGPUResourcesResponse DescribeGPUResourcesSync(DescribeGPUResourcesRequest req)
        {
            return InternalRequestAsync<DescribeGPUResourcesResponse>(req, "DescribeGPUResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询镜像预热自动卸载策略
        /// </summary>
        /// <param name="req"><see cref="DescribePreCacheImageCleanupPolicyListRequest"/></param>
        /// <returns><see cref="DescribePreCacheImageCleanupPolicyListResponse"/></returns>
        public Task<DescribePreCacheImageCleanupPolicyListResponse> DescribePreCacheImageCleanupPolicyList(DescribePreCacheImageCleanupPolicyListRequest req)
        {
            return InternalRequestAsync<DescribePreCacheImageCleanupPolicyListResponse>(req, "DescribePreCacheImageCleanupPolicyList");
        }

        /// <summary>
        /// 查询镜像预热自动卸载策略
        /// </summary>
        /// <param name="req"><see cref="DescribePreCacheImageCleanupPolicyListRequest"/></param>
        /// <returns><see cref="DescribePreCacheImageCleanupPolicyListResponse"/></returns>
        public DescribePreCacheImageCleanupPolicyListResponse DescribePreCacheImageCleanupPolicyListSync(DescribePreCacheImageCleanupPolicyListRequest req)
        {
            return InternalRequestAsync<DescribePreCacheImageCleanupPolicyListResponse>(req, "DescribePreCacheImageCleanupPolicyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前账号的普通镜像或镜像卷预热列表。默认查询普通镜像，查询镜像卷请将 PreCacheType 设为 image_volume。列表包含主动预热和按需挂载后自动登记的资源。游标分页与偏移量分页不能混用。
        /// </summary>
        /// <param name="req"><see cref="DescribePreCacheImageListRequest"/></param>
        /// <returns><see cref="DescribePreCacheImageListResponse"/></returns>
        public Task<DescribePreCacheImageListResponse> DescribePreCacheImageList(DescribePreCacheImageListRequest req)
        {
            return InternalRequestAsync<DescribePreCacheImageListResponse>(req, "DescribePreCacheImageList");
        }

        /// <summary>
        /// 查询当前账号的普通镜像或镜像卷预热列表。默认查询普通镜像，查询镜像卷请将 PreCacheType 设为 image_volume。列表包含主动预热和按需挂载后自动登记的资源。游标分页与偏移量分页不能混用。
        /// </summary>
        /// <param name="req"><see cref="DescribePreCacheImageListRequest"/></param>
        /// <returns><see cref="DescribePreCacheImageListResponse"/></returns>
        public DescribePreCacheImageListResponse DescribePreCacheImageListSync(DescribePreCacheImageListRequest req)
        {
            return InternalRequestAsync<DescribePreCacheImageListResponse>(req, "DescribePreCacheImageList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询普通镜像或镜像卷的预热状态。查询镜像卷请将 PreCacheType 设为 image_volume。可按预热资源 ID 或镜像参数查询，两种方式互斥。
        /// </summary>
        /// <param name="req"><see cref="DescribePreCacheImageTaskRequest"/></param>
        /// <returns><see cref="DescribePreCacheImageTaskResponse"/></returns>
        public Task<DescribePreCacheImageTaskResponse> DescribePreCacheImageTask(DescribePreCacheImageTaskRequest req)
        {
            return InternalRequestAsync<DescribePreCacheImageTaskResponse>(req, "DescribePreCacheImageTask");
        }

        /// <summary>
        /// 查询普通镜像或镜像卷的预热状态。查询镜像卷请将 PreCacheType 设为 image_volume。可按预热资源 ID 或镜像参数查询，两种方式互斥。
        /// </summary>
        /// <param name="req"><see cref="DescribePreCacheImageTaskRequest"/></param>
        /// <returns><see cref="DescribePreCacheImageTaskResponse"/></returns>
        public DescribePreCacheImageTaskResponse DescribePreCacheImageTaskSync(DescribePreCacheImageTaskRequest req)
        {
            return InternalRequestAsync<DescribePreCacheImageTaskResponse>(req, "DescribePreCacheImageTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前调用账号的资源配额和当前总用量，以及账号下各配额组的资源配额和当前用量
        /// </summary>
        /// <param name="req"><see cref="DescribeQuotaOverviewRequest"/></param>
        /// <returns><see cref="DescribeQuotaOverviewResponse"/></returns>
        public Task<DescribeQuotaOverviewResponse> DescribeQuotaOverview(DescribeQuotaOverviewRequest req)
        {
            return InternalRequestAsync<DescribeQuotaOverviewResponse>(req, "DescribeQuotaOverview");
        }

        /// <summary>
        /// 查询当前调用账号的资源配额和当前总用量，以及账号下各配额组的资源配额和当前用量
        /// </summary>
        /// <param name="req"><see cref="DescribeQuotaOverviewRequest"/></param>
        /// <returns><see cref="DescribeQuotaOverviewResponse"/></returns>
        public DescribeQuotaOverviewResponse DescribeQuotaOverviewSync(DescribeQuotaOverviewRequest req)
        {
            return InternalRequestAsync<DescribeQuotaOverviewResponse>(req, "DescribeQuotaOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按 RegistryId 查询 Registry 详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRequest"/></param>
        /// <returns><see cref="DescribeRegistryResponse"/></returns>
        public Task<DescribeRegistryResponse> DescribeRegistry(DescribeRegistryRequest req)
        {
            return InternalRequestAsync<DescribeRegistryResponse>(req, "DescribeRegistry");
        }

        /// <summary>
        /// 按 RegistryId 查询 Registry 详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRequest"/></param>
        /// <returns><see cref="DescribeRegistryResponse"/></returns>
        public DescribeRegistryResponse DescribeRegistrySync(DescribeRegistryRequest req)
        {
            return InternalRequestAsync<DescribeRegistryResponse>(req, "DescribeRegistry")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询指定Registry / Record / Version的审计日志。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryAuditLogListRequest"/></param>
        /// <returns><see cref="DescribeRegistryAuditLogListResponse"/></returns>
        public Task<DescribeRegistryAuditLogListResponse> DescribeRegistryAuditLogList(DescribeRegistryAuditLogListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryAuditLogListResponse>(req, "DescribeRegistryAuditLogList");
        }

        /// <summary>
        /// 分页查询指定Registry / Record / Version的审计日志。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryAuditLogListRequest"/></param>
        /// <returns><see cref="DescribeRegistryAuditLogListResponse"/></returns>
        public DescribeRegistryAuditLogListResponse DescribeRegistryAuditLogListSync(DescribeRegistryAuditLogListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryAuditLogListResponse>(req, "DescribeRegistryAuditLogList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询当前租户可见的 Registry 列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryListRequest"/></param>
        /// <returns><see cref="DescribeRegistryListResponse"/></returns>
        public Task<DescribeRegistryListResponse> DescribeRegistryList(DescribeRegistryListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryListResponse>(req, "DescribeRegistryList");
        }

        /// <summary>
        /// 分页查询当前租户可见的 Registry 列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryListRequest"/></param>
        /// <returns><see cref="DescribeRegistryListResponse"/></returns>
        public DescribeRegistryListResponse DescribeRegistryListSync(DescribeRegistryListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryListResponse>(req, "DescribeRegistryList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// RegistryId 必填。大写常量 MARKETPLACE 表示服务端主 YAML marketplace.registry_ids 配置的工具市场；真实 reg-xxx 表示具体 Registry。省略、空字符串、null 或其他大小写均拒绝。市场读取要求已认证身份，只返回配置来源内未删除、已审批的可读版本，文件还须 READY 和有效制品；不回退私有目录。 RecordId 必填，VersionId/Label 互斥，均省略解析 stable；市场无可读 stable 返回 ResourceNotFound，不回退 latest。市场 Record/Version 使用公开字段投影，隐藏创建者、租户、审批动作和 SourceConfig。普通模式保留原 AppID/归属，由后端执行 Record 级 CAM batch 检查。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRecordRequest"/></param>
        /// <returns><see cref="DescribeRegistryRecordResponse"/></returns>
        public Task<DescribeRegistryRecordResponse> DescribeRegistryRecord(DescribeRegistryRecordRequest req)
        {
            return InternalRequestAsync<DescribeRegistryRecordResponse>(req, "DescribeRegistryRecord");
        }

        /// <summary>
        /// RegistryId 必填。大写常量 MARKETPLACE 表示服务端主 YAML marketplace.registry_ids 配置的工具市场；真实 reg-xxx 表示具体 Registry。省略、空字符串、null 或其他大小写均拒绝。市场读取要求已认证身份，只返回配置来源内未删除、已审批的可读版本，文件还须 READY 和有效制品；不回退私有目录。 RecordId 必填，VersionId/Label 互斥，均省略解析 stable；市场无可读 stable 返回 ResourceNotFound，不回退 latest。市场 Record/Version 使用公开字段投影，隐藏创建者、租户、审批动作和 SourceConfig。普通模式保留原 AppID/归属，由后端执行 Record 级 CAM batch 检查。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRecordRequest"/></param>
        /// <returns><see cref="DescribeRegistryRecordResponse"/></returns>
        public DescribeRegistryRecordResponse DescribeRegistryRecordSync(DescribeRegistryRecordRequest req)
        {
            return InternalRequestAsync<DescribeRegistryRecordResponse>(req, "DescribeRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// RegistryId 必填。大写常量 MARKETPLACE 表示服务端主 YAML marketplace.registry_ids 配置的工具市场；真实 reg-xxx 表示具体 Registry。省略、空字符串、null 或其他大小写均拒绝。市场读取要求已认证身份，只返回配置来源内未删除、已审批的可读版本，文件还须 READY 和有效制品；不回退私有目录。 返回至少有一个市场可读版本的 Record；去重、过滤、计数后分页，VersionCount/LabelSet 只反映市场可读版本，隐藏租户及创建者信息。真实 RegistryId 保留原 AppID/CAM 资源过滤，接口由后端自行鉴权。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRecordListRequest"/></param>
        /// <returns><see cref="DescribeRegistryRecordListResponse"/></returns>
        public Task<DescribeRegistryRecordListResponse> DescribeRegistryRecordList(DescribeRegistryRecordListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryRecordListResponse>(req, "DescribeRegistryRecordList");
        }

        /// <summary>
        /// RegistryId 必填。大写常量 MARKETPLACE 表示服务端主 YAML marketplace.registry_ids 配置的工具市场；真实 reg-xxx 表示具体 Registry。省略、空字符串、null 或其他大小写均拒绝。市场读取要求已认证身份，只返回配置来源内未删除、已审批的可读版本，文件还须 READY 和有效制品；不回退私有目录。 返回至少有一个市场可读版本的 Record；去重、过滤、计数后分页，VersionCount/LabelSet 只反映市场可读版本，隐藏租户及创建者信息。真实 RegistryId 保留原 AppID/CAM 资源过滤，接口由后端自行鉴权。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRecordListRequest"/></param>
        /// <returns><see cref="DescribeRegistryRecordListResponse"/></returns>
        public DescribeRegistryRecordListResponse DescribeRegistryRecordListSync(DescribeRegistryRecordListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryRecordListResponse>(req, "DescribeRegistryRecordList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// RegistryId 必填。大写常量 MARKETPLACE 表示服务端主 YAML marketplace.registry_ids 配置的工具市场；真实 reg-xxx 表示具体 Registry。省略、空字符串、null 或其他大小写均拒绝。市场读取要求已认证身份，只返回配置来源内未删除、已审批的可读版本，文件还须 READY 和有效制品；不回退私有目录。 RecordId 市场可选、普通必填。固定版本查询用 DescribeRegistryRecord；record_id/version_id Filters 已删除。Filters 不扩大权限；市场默认浏览传 label=stable。普通模式保留 AppID 与 CAM，市场版本显式投影公开字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRecordVersionListRequest"/></param>
        /// <returns><see cref="DescribeRegistryRecordVersionListResponse"/></returns>
        public Task<DescribeRegistryRecordVersionListResponse> DescribeRegistryRecordVersionList(DescribeRegistryRecordVersionListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryRecordVersionListResponse>(req, "DescribeRegistryRecordVersionList");
        }

        /// <summary>
        /// RegistryId 必填。大写常量 MARKETPLACE 表示服务端主 YAML marketplace.registry_ids 配置的工具市场；真实 reg-xxx 表示具体 Registry。省略、空字符串、null 或其他大小写均拒绝。市场读取要求已认证身份，只返回配置来源内未删除、已审批的可读版本，文件还须 READY 和有效制品；不回退私有目录。 RecordId 市场可选、普通必填。固定版本查询用 DescribeRegistryRecord；record_id/version_id Filters 已删除。Filters 不扩大权限；市场默认浏览传 label=stable。普通模式保留 AppID 与 CAM，市场版本显式投影公开字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeRegistryRecordVersionListRequest"/></param>
        /// <returns><see cref="DescribeRegistryRecordVersionListResponse"/></returns>
        public DescribeRegistryRecordVersionListResponse DescribeRegistryRecordVersionListSync(DescribeRegistryRecordVersionListRequest req)
        {
            return InternalRequestAsync<DescribeRegistryRecordVersionListResponse>(req, "DescribeRegistryRecordVersionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询沙箱实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxInstanceListRequest"/></param>
        /// <returns><see cref="DescribeSandboxInstanceListResponse"/></returns>
        public Task<DescribeSandboxInstanceListResponse> DescribeSandboxInstanceList(DescribeSandboxInstanceListRequest req)
        {
            return InternalRequestAsync<DescribeSandboxInstanceListResponse>(req, "DescribeSandboxInstanceList");
        }

        /// <summary>
        /// 查询沙箱实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxInstanceListRequest"/></param>
        /// <returns><see cref="DescribeSandboxInstanceListResponse"/></returns>
        public DescribeSandboxInstanceListResponse DescribeSandboxInstanceListSync(DescribeSandboxInstanceListRequest req)
        {
            return InternalRequestAsync<DescribeSandboxInstanceListResponse>(req, "DescribeSandboxInstanceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询沙箱实例
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxInstancesRequest"/></param>
        /// <returns><see cref="DescribeSandboxInstancesResponse"/></returns>
        public Task<DescribeSandboxInstancesResponse> DescribeSandboxInstances(DescribeSandboxInstancesRequest req)
        {
            return InternalRequestAsync<DescribeSandboxInstancesResponse>(req, "DescribeSandboxInstances");
        }

        /// <summary>
        /// 查询沙箱实例
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxInstancesRequest"/></param>
        /// <returns><see cref="DescribeSandboxInstancesResponse"/></returns>
        public DescribeSandboxInstancesResponse DescribeSandboxInstancesSync(DescribeSandboxInstancesRequest req)
        {
            return InternalRequestAsync<DescribeSandboxInstancesResponse>(req, "DescribeSandboxInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询沙箱快照
        /// 该接口属于 Runtime Snapshot API ，当前为预览版本（Beta）。接口后续可能发生不兼容变更或被弃用，不保证向后兼容。请关注后续版本及变更说明，并根据需要调整调用代码。
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxSnapshotListRequest"/></param>
        /// <returns><see cref="DescribeSandboxSnapshotListResponse"/></returns>
        public Task<DescribeSandboxSnapshotListResponse> DescribeSandboxSnapshotList(DescribeSandboxSnapshotListRequest req)
        {
            return InternalRequestAsync<DescribeSandboxSnapshotListResponse>(req, "DescribeSandboxSnapshotList");
        }

        /// <summary>
        /// 查询沙箱快照
        /// 该接口属于 Runtime Snapshot API ，当前为预览版本（Beta）。接口后续可能发生不兼容变更或被弃用，不保证向后兼容。请关注后续版本及变更说明，并根据需要调整调用代码。
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxSnapshotListRequest"/></param>
        /// <returns><see cref="DescribeSandboxSnapshotListResponse"/></returns>
        public DescribeSandboxSnapshotListResponse DescribeSandboxSnapshotListSync(DescribeSandboxSnapshotListRequest req)
        {
            return InternalRequestAsync<DescribeSandboxSnapshotListResponse>(req, "DescribeSandboxSnapshotList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询沙箱工具列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxToolListRequest"/></param>
        /// <returns><see cref="DescribeSandboxToolListResponse"/></returns>
        public Task<DescribeSandboxToolListResponse> DescribeSandboxToolList(DescribeSandboxToolListRequest req)
        {
            return InternalRequestAsync<DescribeSandboxToolListResponse>(req, "DescribeSandboxToolList");
        }

        /// <summary>
        /// 查询沙箱工具列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSandboxToolListRequest"/></param>
        /// <returns><see cref="DescribeSandboxToolListResponse"/></returns>
        public DescribeSandboxToolListResponse DescribeSandboxToolListSync(DescribeSandboxToolListRequest req)
        {
            return InternalRequestAsync<DescribeSandboxToolListResponse>(req, "DescribeSandboxToolList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询会话。
        /// 
        /// 查询指定会话的信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionRequest"/></param>
        /// <returns><see cref="DescribeSessionResponse"/></returns>
        public Task<DescribeSessionResponse> DescribeSession(DescribeSessionRequest req)
        {
            return InternalRequestAsync<DescribeSessionResponse>(req, "DescribeSession");
        }

        /// <summary>
        /// 查询会话。
        /// 
        /// 查询指定会话的信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionRequest"/></param>
        /// <returns><see cref="DescribeSessionResponse"/></returns>
        public DescribeSessionResponse DescribeSessionSync(DescribeSessionRequest req)
        {
            return InternalRequestAsync<DescribeSessionResponse>(req, "DescribeSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询会话空间详情。
        /// 查询指定会话空间的详细信息，查询成功后返回会话空间的名称、描述、状态、所属地域及创建时间等信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionSpaceRequest"/></param>
        /// <returns><see cref="DescribeSessionSpaceResponse"/></returns>
        public Task<DescribeSessionSpaceResponse> DescribeSessionSpace(DescribeSessionSpaceRequest req)
        {
            return InternalRequestAsync<DescribeSessionSpaceResponse>(req, "DescribeSessionSpace");
        }

        /// <summary>
        /// 查询会话空间详情。
        /// 查询指定会话空间的详细信息，查询成功后返回会话空间的名称、描述、状态、所属地域及创建时间等信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionSpaceRequest"/></param>
        /// <returns><see cref="DescribeSessionSpaceResponse"/></returns>
        public DescribeSessionSpaceResponse DescribeSessionSpaceSync(DescribeSessionSpaceRequest req)
        {
            return InternalRequestAsync<DescribeSessionSpaceResponse>(req, "DescribeSessionSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询当前应用和地域下的会话空间。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionSpacesRequest"/></param>
        /// <returns><see cref="DescribeSessionSpacesResponse"/></returns>
        public Task<DescribeSessionSpacesResponse> DescribeSessionSpaces(DescribeSessionSpacesRequest req)
        {
            return InternalRequestAsync<DescribeSessionSpacesResponse>(req, "DescribeSessionSpaces");
        }

        /// <summary>
        /// 分页查询当前应用和地域下的会话空间。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionSpacesRequest"/></param>
        /// <returns><see cref="DescribeSessionSpacesResponse"/></returns>
        public DescribeSessionSpacesResponse DescribeSessionSpacesSync(DescribeSessionSpacesRequest req)
        {
            return InternalRequestAsync<DescribeSessionSpacesResponse>(req, "DescribeSessionSpaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询会话列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionsRequest"/></param>
        /// <returns><see cref="DescribeSessionsResponse"/></returns>
        public Task<DescribeSessionsResponse> DescribeSessions(DescribeSessionsRequest req)
        {
            return InternalRequestAsync<DescribeSessionsResponse>(req, "DescribeSessions");
        }

        /// <summary>
        /// 查询会话列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionsRequest"/></param>
        /// <returns><see cref="DescribeSessionsResponse"/></returns>
        public DescribeSessionsResponse DescribeSessionsSync(DescribeSessionsRequest req)
        {
            return InternalRequestAsync<DescribeSessionsResponse>(req, "DescribeSessions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 Volume 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeVolumeListRequest"/></param>
        /// <returns><see cref="DescribeVolumeListResponse"/></returns>
        public Task<DescribeVolumeListResponse> DescribeVolumeList(DescribeVolumeListRequest req)
        {
            return InternalRequestAsync<DescribeVolumeListResponse>(req, "DescribeVolumeList");
        }

        /// <summary>
        /// 查询 Volume 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeVolumeListRequest"/></param>
        /// <returns><see cref="DescribeVolumeListResponse"/></returns>
        public DescribeVolumeListResponse DescribeVolumeListSync(DescribeVolumeListRequest req)
        {
            return InternalRequestAsync<DescribeVolumeListResponse>(req, "DescribeVolumeList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 VolumeTemplate 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeVolumeTemplateListRequest"/></param>
        /// <returns><see cref="DescribeVolumeTemplateListResponse"/></returns>
        public Task<DescribeVolumeTemplateListResponse> DescribeVolumeTemplateList(DescribeVolumeTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeVolumeTemplateListResponse>(req, "DescribeVolumeTemplateList");
        }

        /// <summary>
        /// 查询 VolumeTemplate 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeVolumeTemplateListRequest"/></param>
        /// <returns><see cref="DescribeVolumeTemplateListResponse"/></returns>
        public DescribeVolumeTemplateListResponse DescribeVolumeTemplateListSync(DescribeVolumeTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeVolumeTemplateListResponse>(req, "DescribeVolumeTemplateList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取 Skill 包下载 URL。VersionId 与 Label 互斥；均省略时使用 Stable。响应包含 ResolvedVersionId，便于调用方回填。
        /// </summary>
        /// <param name="req"><see cref="GetSkillPackageDownloadURLRequest"/></param>
        /// <returns><see cref="GetSkillPackageDownloadURLResponse"/></returns>
        public Task<GetSkillPackageDownloadURLResponse> GetSkillPackageDownloadURL(GetSkillPackageDownloadURLRequest req)
        {
            return InternalRequestAsync<GetSkillPackageDownloadURLResponse>(req, "GetSkillPackageDownloadURL");
        }

        /// <summary>
        /// 获取 Skill 包下载 URL。VersionId 与 Label 互斥；均省略时使用 Stable。响应包含 ResolvedVersionId，便于调用方回填。
        /// </summary>
        /// <param name="req"><see cref="GetSkillPackageDownloadURLRequest"/></param>
        /// <returns><see cref="GetSkillPackageDownloadURLResponse"/></returns>
        public GetSkillPackageDownloadURLResponse GetSkillPackageDownloadURLSync(GetSkillPackageDownloadURLRequest req)
        {
            return InternalRequestAsync<GetSkillPackageDownloadURLResponse>(req, "GetSkillPackageDownloadURL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为 FAILED / EXPIRED 的 TAR Skill Version 生成新的上传尝试；VersionId 与 Revision 保持不变。
        /// </summary>
        /// <param name="req"><see cref="GetSkillPackageUploadURLRequest"/></param>
        /// <returns><see cref="GetSkillPackageUploadURLResponse"/></returns>
        public Task<GetSkillPackageUploadURLResponse> GetSkillPackageUploadURL(GetSkillPackageUploadURLRequest req)
        {
            return InternalRequestAsync<GetSkillPackageUploadURLResponse>(req, "GetSkillPackageUploadURL");
        }

        /// <summary>
        /// 为 FAILED / EXPIRED 的 TAR Skill Version 生成新的上传尝试；VersionId 与 Revision 保持不变。
        /// </summary>
        /// <param name="req"><see cref="GetSkillPackageUploadURLRequest"/></param>
        /// <returns><see cref="GetSkillPackageUploadURLResponse"/></returns>
        public GetSkillPackageUploadURLResponse GetSkillPackageUploadURLSync(GetSkillPackageUploadURLRequest req)
        {
            return InternalRequestAsync<GetSkillPackageUploadURLResponse>(req, "GetSkillPackageUploadURL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 Deployment
        /// </summary>
        /// <param name="req"><see cref="ModifyDeploymentRequest"/></param>
        /// <returns><see cref="ModifyDeploymentResponse"/></returns>
        public Task<ModifyDeploymentResponse> ModifyDeployment(ModifyDeploymentRequest req)
        {
            return InternalRequestAsync<ModifyDeploymentResponse>(req, "ModifyDeployment");
        }

        /// <summary>
        /// 修改 Deployment
        /// </summary>
        /// <param name="req"><see cref="ModifyDeploymentRequest"/></param>
        /// <returns><see cref="ModifyDeploymentResponse"/></returns>
        public ModifyDeploymentResponse ModifyDeploymentSync(ModifyDeploymentRequest req)
        {
            return InternalRequestAsync<ModifyDeploymentResponse>(req, "ModifyDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 仅同步修改当前租户 GPU 资源组的名称，允许重名、同名重试；不修改规格、数量、计费期限或续费标记。不存在或不属于当前租户的资源组返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="ModifyGPUResourceGroupRequest"/></param>
        /// <returns><see cref="ModifyGPUResourceGroupResponse"/></returns>
        public Task<ModifyGPUResourceGroupResponse> ModifyGPUResourceGroup(ModifyGPUResourceGroupRequest req)
        {
            return InternalRequestAsync<ModifyGPUResourceGroupResponse>(req, "ModifyGPUResourceGroup");
        }

        /// <summary>
        /// 仅同步修改当前租户 GPU 资源组的名称，允许重名、同名重试；不修改规格、数量、计费期限或续费标记。不存在或不属于当前租户的资源组返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="ModifyGPUResourceGroupRequest"/></param>
        /// <returns><see cref="ModifyGPUResourceGroupResponse"/></returns>
        public ModifyGPUResourceGroupResponse ModifyGPUResourceGroupSync(ModifyGPUResourceGroupRequest req)
        {
            return InternalRequestAsync<ModifyGPUResourceGroupResponse>(req, "ModifyGPUResourceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改会话信息
        /// </summary>
        /// <param name="req"><see cref="ModifySessionRequest"/></param>
        /// <returns><see cref="ModifySessionResponse"/></returns>
        public Task<ModifySessionResponse> ModifySession(ModifySessionRequest req)
        {
            return InternalRequestAsync<ModifySessionResponse>(req, "ModifySession");
        }

        /// <summary>
        /// 修改会话信息
        /// </summary>
        /// <param name="req"><see cref="ModifySessionRequest"/></param>
        /// <returns><see cref="ModifySessionResponse"/></returns>
        public ModifySessionResponse ModifySessionSync(ModifySessionRequest req)
        {
            return InternalRequestAsync<ModifySessionResponse>(req, "ModifySession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改会话空间。
        /// 修改指定会话空间的名称和描述，修改成功后返回更新后的会话空间信息。默认会话空间允许修改名称和描述。
        /// </summary>
        /// <param name="req"><see cref="ModifySessionSpaceRequest"/></param>
        /// <returns><see cref="ModifySessionSpaceResponse"/></returns>
        public Task<ModifySessionSpaceResponse> ModifySessionSpace(ModifySessionSpaceRequest req)
        {
            return InternalRequestAsync<ModifySessionSpaceResponse>(req, "ModifySessionSpace");
        }

        /// <summary>
        /// 修改会话空间。
        /// 修改指定会话空间的名称和描述，修改成功后返回更新后的会话空间信息。默认会话空间允许修改名称和描述。
        /// </summary>
        /// <param name="req"><see cref="ModifySessionSpaceRequest"/></param>
        /// <returns><see cref="ModifySessionSpaceResponse"/></returns>
        public ModifySessionSpaceResponse ModifySessionSpaceSync(ModifySessionSpaceRequest req)
        {
            return InternalRequestAsync<ModifySessionSpaceResponse>(req, "ModifySessionSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 暂停沙箱实例
        /// </summary>
        /// <param name="req"><see cref="PauseSandboxInstanceRequest"/></param>
        /// <returns><see cref="PauseSandboxInstanceResponse"/></returns>
        public Task<PauseSandboxInstanceResponse> PauseSandboxInstance(PauseSandboxInstanceRequest req)
        {
            return InternalRequestAsync<PauseSandboxInstanceResponse>(req, "PauseSandboxInstance");
        }

        /// <summary>
        /// 暂停沙箱实例
        /// </summary>
        /// <param name="req"><see cref="PauseSandboxInstanceRequest"/></param>
        /// <returns><see cref="PauseSandboxInstanceResponse"/></returns>
        public PauseSandboxInstanceResponse PauseSandboxInstanceSync(PauseSandboxInstanceRequest req)
        {
            return InternalRequestAsync<PauseSandboxInstanceResponse>(req, "PauseSandboxInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对 Record 的指定 Version 或 Label 目标发起一次预览调用。VersionId 与 Label 互斥；均省略时使用 Stable。不创建 Version、不修改 Label。
        /// </summary>
        /// <param name="req"><see cref="PreviewRegistryRecordRequest"/></param>
        /// <returns><see cref="PreviewRegistryRecordResponse"/></returns>
        public Task<PreviewRegistryRecordResponse> PreviewRegistryRecord(PreviewRegistryRecordRequest req)
        {
            return InternalRequestAsync<PreviewRegistryRecordResponse>(req, "PreviewRegistryRecord");
        }

        /// <summary>
        /// 对 Record 的指定 Version 或 Label 目标发起一次预览调用。VersionId 与 Label 互斥；均省略时使用 Stable。不创建 Version、不修改 Label。
        /// </summary>
        /// <param name="req"><see cref="PreviewRegistryRecordRequest"/></param>
        /// <returns><see cref="PreviewRegistryRecordResponse"/></returns>
        public PreviewRegistryRecordResponse PreviewRegistryRecordSync(PreviewRegistryRecordRequest req)
        {
            return InternalRequestAsync<PreviewRegistryRecordResponse>(req, "PreviewRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 驳回 Version 审批：PENDING_APPROVAL → REJECTED。Comment 必填。
        /// </summary>
        /// <param name="req"><see cref="RejectRegistryRecordRequest"/></param>
        /// <returns><see cref="RejectRegistryRecordResponse"/></returns>
        public Task<RejectRegistryRecordResponse> RejectRegistryRecord(RejectRegistryRecordRequest req)
        {
            return InternalRequestAsync<RejectRegistryRecordResponse>(req, "RejectRegistryRecord");
        }

        /// <summary>
        /// 驳回 Version 审批：PENDING_APPROVAL → REJECTED。Comment 必填。
        /// </summary>
        /// <param name="req"><see cref="RejectRegistryRecordRequest"/></param>
        /// <returns><see cref="RejectRegistryRecordResponse"/></returns>
        public RejectRegistryRecordResponse RejectRegistryRecordSync(RejectRegistryRecordRequest req)
        {
            return InternalRequestAsync<RejectRegistryRecordResponse>(req, "RejectRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 沙箱实例资源升降配
        /// </summary>
        /// <param name="req"><see cref="ResizeSandboxInstanceRequest"/></param>
        /// <returns><see cref="ResizeSandboxInstanceResponse"/></returns>
        public Task<ResizeSandboxInstanceResponse> ResizeSandboxInstance(ResizeSandboxInstanceRequest req)
        {
            return InternalRequestAsync<ResizeSandboxInstanceResponse>(req, "ResizeSandboxInstance");
        }

        /// <summary>
        /// 沙箱实例资源升降配
        /// </summary>
        /// <param name="req"><see cref="ResizeSandboxInstanceRequest"/></param>
        /// <returns><see cref="ResizeSandboxInstanceResponse"/></returns>
        public ResizeSandboxInstanceResponse ResizeSandboxInstanceSync(ResizeSandboxInstanceRequest req)
        {
            return InternalRequestAsync<ResizeSandboxInstanceResponse>(req, "ResizeSandboxInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 恢复沙箱实例
        /// </summary>
        /// <param name="req"><see cref="ResumeSandboxInstanceRequest"/></param>
        /// <returns><see cref="ResumeSandboxInstanceResponse"/></returns>
        public Task<ResumeSandboxInstanceResponse> ResumeSandboxInstance(ResumeSandboxInstanceRequest req)
        {
            return InternalRequestAsync<ResumeSandboxInstanceResponse>(req, "ResumeSandboxInstance");
        }

        /// <summary>
        /// 恢复沙箱实例
        /// </summary>
        /// <param name="req"><see cref="ResumeSandboxInstanceRequest"/></param>
        /// <returns><see cref="ResumeSandboxInstanceResponse"/></returns>
        public ResumeSandboxInstanceResponse ResumeSandboxInstanceSync(ResumeSandboxInstanceRequest req)
        {
            return InternalRequestAsync<ResumeSandboxInstanceResponse>(req, "ResumeSandboxInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启动沙箱实例
        /// </summary>
        /// <param name="req"><see cref="StartSandboxInstanceRequest"/></param>
        /// <returns><see cref="StartSandboxInstanceResponse"/></returns>
        public Task<StartSandboxInstanceResponse> StartSandboxInstance(StartSandboxInstanceRequest req)
        {
            return InternalRequestAsync<StartSandboxInstanceResponse>(req, "StartSandboxInstance");
        }

        /// <summary>
        /// 启动沙箱实例
        /// </summary>
        /// <param name="req"><see cref="StartSandboxInstanceRequest"/></param>
        /// <returns><see cref="StartSandboxInstanceResponse"/></returns>
        public StartSandboxInstanceResponse StartSandboxInstanceSync(StartSandboxInstanceRequest req)
        {
            return InternalRequestAsync<StartSandboxInstanceResponse>(req, "StartSandboxInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止沙箱实例
        /// </summary>
        /// <param name="req"><see cref="StopSandboxInstanceRequest"/></param>
        /// <returns><see cref="StopSandboxInstanceResponse"/></returns>
        public Task<StopSandboxInstanceResponse> StopSandboxInstance(StopSandboxInstanceRequest req)
        {
            return InternalRequestAsync<StopSandboxInstanceResponse>(req, "StopSandboxInstance");
        }

        /// <summary>
        /// 停止沙箱实例
        /// </summary>
        /// <param name="req"><see cref="StopSandboxInstanceRequest"/></param>
        /// <returns><see cref="StopSandboxInstanceResponse"/></returns>
        public StopSandboxInstanceResponse StopSandboxInstanceSync(StopSandboxInstanceRequest req)
        {
            return InternalRequestAsync<StopSandboxInstanceResponse>(req, "StopSandboxInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 触发一次从远端拉取描述符 / 元数据的同步。可通过互斥的 VersionId 或 Label 指定来源 Version，均省略时默认使用 Stable。有变化时创建新 Version 并移动 Latest；来源必须 SourceType=URL_IMPORT，否则返回 UnsupportedOperation.SourceType。
        /// </summary>
        /// <param name="req"><see cref="SyncRegistryRecordRequest"/></param>
        /// <returns><see cref="SyncRegistryRecordResponse"/></returns>
        public Task<SyncRegistryRecordResponse> SyncRegistryRecord(SyncRegistryRecordRequest req)
        {
            return InternalRequestAsync<SyncRegistryRecordResponse>(req, "SyncRegistryRecord");
        }

        /// <summary>
        /// 触发一次从远端拉取描述符 / 元数据的同步。可通过互斥的 VersionId 或 Label 指定来源 Version，均省略时默认使用 Stable。有变化时创建新 Version 并移动 Latest；来源必须 SourceType=URL_IMPORT，否则返回 UnsupportedOperation.SourceType。
        /// </summary>
        /// <param name="req"><see cref="SyncRegistryRecordRequest"/></param>
        /// <returns><see cref="SyncRegistryRecordResponse"/></returns>
        public SyncRegistryRecordResponse SyncRegistryRecordSync(SyncRegistryRecordRequest req)
        {
            return InternalRequestAsync<SyncRegistryRecordResponse>(req, "SyncRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新镜像预热自动卸载策略
        /// </summary>
        /// <param name="req"><see cref="UpdatePreCacheImageCleanupPolicyRequest"/></param>
        /// <returns><see cref="UpdatePreCacheImageCleanupPolicyResponse"/></returns>
        public Task<UpdatePreCacheImageCleanupPolicyResponse> UpdatePreCacheImageCleanupPolicy(UpdatePreCacheImageCleanupPolicyRequest req)
        {
            return InternalRequestAsync<UpdatePreCacheImageCleanupPolicyResponse>(req, "UpdatePreCacheImageCleanupPolicy");
        }

        /// <summary>
        /// 更新镜像预热自动卸载策略
        /// </summary>
        /// <param name="req"><see cref="UpdatePreCacheImageCleanupPolicyRequest"/></param>
        /// <returns><see cref="UpdatePreCacheImageCleanupPolicyResponse"/></returns>
        public UpdatePreCacheImageCleanupPolicyResponse UpdatePreCacheImageCleanupPolicySync(UpdatePreCacheImageCleanupPolicyRequest req)
        {
            return InternalRequestAsync<UpdatePreCacheImageCleanupPolicyResponse>(req, "UpdatePreCacheImageCleanupPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 Registry 的可变元数据。
        /// </summary>
        /// <param name="req"><see cref="UpdateRegistryRequest"/></param>
        /// <returns><see cref="UpdateRegistryResponse"/></returns>
        public Task<UpdateRegistryResponse> UpdateRegistry(UpdateRegistryRequest req)
        {
            return InternalRequestAsync<UpdateRegistryResponse>(req, "UpdateRegistry");
        }

        /// <summary>
        /// 更新 Registry 的可变元数据。
        /// </summary>
        /// <param name="req"><see cref="UpdateRegistryRequest"/></param>
        /// <returns><see cref="UpdateRegistryResponse"/></returns>
        public UpdateRegistryResponse UpdateRegistrySync(UpdateRegistryRequest req)
        {
            return InternalRequestAsync<UpdateRegistryResponse>(req, "UpdateRegistry")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 Registry Record。两种互斥模式：①Record 更新模式：不提交任何 Source / CustomDescriptors，可通过 Description、LabelMutations 修改元数据与 Label（至少提交一项）；②Version 创建模式：提交且仅提交一种与现有 DescriptorType 匹配的内容输入，可选 VersionName / ChangeLog / SupportedHarnessVersions / Metadata，禁止 Description / LabelMutations，服务端创建下一个 Revision。PLUGIN 使用 FileSource.Type=FILE 上传原始文件；FileSource.Type=VERSION 可为 Skill 或 Plugin 复用同一 Record 下未删除且 READY 的文件版本，填写 SourceVersionId，不复制来源版本的 Metadata 或 SupportedHarnessVersions。Metadata 以 Name/Value 字符串数组传输，所有层级 key 必须小写；两项版本属性省略时分别为空对象和空列表，不继承上一版本。取代原 ChangeRegistryRecordStableVersion / RollbackRegistryRecordVersion / Create*RegistryRecordVersion。
        /// </summary>
        /// <param name="req"><see cref="UpdateRegistryRecordRequest"/></param>
        /// <returns><see cref="UpdateRegistryRecordResponse"/></returns>
        public Task<UpdateRegistryRecordResponse> UpdateRegistryRecord(UpdateRegistryRecordRequest req)
        {
            return InternalRequestAsync<UpdateRegistryRecordResponse>(req, "UpdateRegistryRecord");
        }

        /// <summary>
        /// 更新 Registry Record。两种互斥模式：①Record 更新模式：不提交任何 Source / CustomDescriptors，可通过 Description、LabelMutations 修改元数据与 Label（至少提交一项）；②Version 创建模式：提交且仅提交一种与现有 DescriptorType 匹配的内容输入，可选 VersionName / ChangeLog / SupportedHarnessVersions / Metadata，禁止 Description / LabelMutations，服务端创建下一个 Revision。PLUGIN 使用 FileSource.Type=FILE 上传原始文件；FileSource.Type=VERSION 可为 Skill 或 Plugin 复用同一 Record 下未删除且 READY 的文件版本，填写 SourceVersionId，不复制来源版本的 Metadata 或 SupportedHarnessVersions。Metadata 以 Name/Value 字符串数组传输，所有层级 key 必须小写；两项版本属性省略时分别为空对象和空列表，不继承上一版本。取代原 ChangeRegistryRecordStableVersion / RollbackRegistryRecordVersion / Create*RegistryRecordVersion。
        /// </summary>
        /// <param name="req"><see cref="UpdateRegistryRecordRequest"/></param>
        /// <returns><see cref="UpdateRegistryRecordResponse"/></returns>
        public UpdateRegistryRecordResponse UpdateRegistryRecordSync(UpdateRegistryRecordRequest req)
        {
            return InternalRequestAsync<UpdateRegistryRecordResponse>(req, "UpdateRegistryRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新沙箱实例
        /// </summary>
        /// <param name="req"><see cref="UpdateSandboxInstanceRequest"/></param>
        /// <returns><see cref="UpdateSandboxInstanceResponse"/></returns>
        public Task<UpdateSandboxInstanceResponse> UpdateSandboxInstance(UpdateSandboxInstanceRequest req)
        {
            return InternalRequestAsync<UpdateSandboxInstanceResponse>(req, "UpdateSandboxInstance");
        }

        /// <summary>
        /// 更新沙箱实例
        /// </summary>
        /// <param name="req"><see cref="UpdateSandboxInstanceRequest"/></param>
        /// <returns><see cref="UpdateSandboxInstanceResponse"/></returns>
        public UpdateSandboxInstanceResponse UpdateSandboxInstanceSync(UpdateSandboxInstanceRequest req)
        {
            return InternalRequestAsync<UpdateSandboxInstanceResponse>(req, "UpdateSandboxInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新沙箱工具
        /// </summary>
        /// <param name="req"><see cref="UpdateSandboxToolRequest"/></param>
        /// <returns><see cref="UpdateSandboxToolResponse"/></returns>
        public Task<UpdateSandboxToolResponse> UpdateSandboxTool(UpdateSandboxToolRequest req)
        {
            return InternalRequestAsync<UpdateSandboxToolResponse>(req, "UpdateSandboxTool");
        }

        /// <summary>
        /// 更新沙箱工具
        /// </summary>
        /// <param name="req"><see cref="UpdateSandboxToolRequest"/></param>
        /// <returns><see cref="UpdateSandboxToolResponse"/></returns>
        public UpdateSandboxToolResponse UpdateSandboxToolSync(UpdateSandboxToolRequest req)
        {
            return InternalRequestAsync<UpdateSandboxToolResponse>(req, "UpdateSandboxTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 Volume
        /// </summary>
        /// <param name="req"><see cref="UpdateVolumeRequest"/></param>
        /// <returns><see cref="UpdateVolumeResponse"/></returns>
        public Task<UpdateVolumeResponse> UpdateVolume(UpdateVolumeRequest req)
        {
            return InternalRequestAsync<UpdateVolumeResponse>(req, "UpdateVolume");
        }

        /// <summary>
        /// 更新 Volume
        /// </summary>
        /// <param name="req"><see cref="UpdateVolumeRequest"/></param>
        /// <returns><see cref="UpdateVolumeResponse"/></returns>
        public UpdateVolumeResponse UpdateVolumeSync(UpdateVolumeRequest req)
        {
            return InternalRequestAsync<UpdateVolumeResponse>(req, "UpdateVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 VolumeTemplate
        /// </summary>
        /// <param name="req"><see cref="UpdateVolumeTemplateRequest"/></param>
        /// <returns><see cref="UpdateVolumeTemplateResponse"/></returns>
        public Task<UpdateVolumeTemplateResponse> UpdateVolumeTemplate(UpdateVolumeTemplateRequest req)
        {
            return InternalRequestAsync<UpdateVolumeTemplateResponse>(req, "UpdateVolumeTemplate");
        }

        /// <summary>
        /// 更新 VolumeTemplate
        /// </summary>
        /// <param name="req"><see cref="UpdateVolumeTemplateRequest"/></param>
        /// <returns><see cref="UpdateVolumeTemplateResponse"/></returns>
        public UpdateVolumeTemplateResponse UpdateVolumeTemplateSync(UpdateVolumeTemplateRequest req)
        {
            return InternalRequestAsync<UpdateVolumeTemplateResponse>(req, "UpdateVolumeTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
