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

namespace TencentCloud.Cbs.V20170312
{

   using System.Threading.Tasks;
   using TencentCloud.Cbs.V20170312.Models;

   public class CbsClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "cbs.tencentcloudapi.com";
       private const string version = "2017-03-12";
       private const string sdkVersion = "SDK_NET_3.0.1562";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public CbsClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public CbsClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 本接口（ApplyDiskBackup）用于回滚备份点到原云硬盘。
        /// 
        /// * 仅支持回滚到原云硬盘上。对于数据盘备份点，如果您需要复制备份点数据到其它云硬盘上，请先使用[CreateSnapshot](/document/product/362/15648) 将备份点转换为快照，然后使用[CreateDisks](/document/product/362/16312) 接口创建新的弹性云硬盘，将快照数据复制到新购云硬盘上。
        /// * 用于回滚的备份点必须处于NORMAL状态。备份点状态可以通过[DescribeDiskBackups](/document/product/362/80278)接口查询，见输出参数中BackupState字段解释。
        /// * 如果是弹性云硬盘，则云硬盘必须处于未挂载状态，云硬盘挂载状态可以通[DescribeDisks](/document/product/362/16315)接口查询，见Attached字段解释；如果是随实例一起购买的非弹性云硬盘，则实例必须处于关机状态，实例状态可以通过[DescribeInstancesStatus](/document/product/213/15738)接口查询。
        /// </summary>
        /// <param name="req"><see cref="ApplyDiskBackupRequest"/></param>
        /// <returns><see cref="ApplyDiskBackupResponse"/></returns>
        public Task<ApplyDiskBackupResponse> ApplyDiskBackup(ApplyDiskBackupRequest req)
        {
            return InternalRequestAsync<ApplyDiskBackupResponse>(req, "ApplyDiskBackup");
        }

        /// <summary>
        /// 本接口（ApplyDiskBackup）用于回滚备份点到原云硬盘。
        /// 
        /// * 仅支持回滚到原云硬盘上。对于数据盘备份点，如果您需要复制备份点数据到其它云硬盘上，请先使用[CreateSnapshot](/document/product/362/15648) 将备份点转换为快照，然后使用[CreateDisks](/document/product/362/16312) 接口创建新的弹性云硬盘，将快照数据复制到新购云硬盘上。
        /// * 用于回滚的备份点必须处于NORMAL状态。备份点状态可以通过[DescribeDiskBackups](/document/product/362/80278)接口查询，见输出参数中BackupState字段解释。
        /// * 如果是弹性云硬盘，则云硬盘必须处于未挂载状态，云硬盘挂载状态可以通[DescribeDisks](/document/product/362/16315)接口查询，见Attached字段解释；如果是随实例一起购买的非弹性云硬盘，则实例必须处于关机状态，实例状态可以通过[DescribeInstancesStatus](/document/product/213/15738)接口查询。
        /// </summary>
        /// <param name="req"><see cref="ApplyDiskBackupRequest"/></param>
        /// <returns><see cref="ApplyDiskBackupResponse"/></returns>
        public ApplyDiskBackupResponse ApplyDiskBackupSync(ApplyDiskBackupRequest req)
        {
            return InternalRequestAsync<ApplyDiskBackupResponse>(req, "ApplyDiskBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ApplySnapshot）用于回滚快照到原云硬盘。
        /// 
        /// * 仅支持回滚到原云硬盘上。对于数据盘快照，如果您需要复制快照数据到其它云硬盘上，请使用[CreateDisks](/document/product/362/16312)接口创建新的弹性云盘，将快照数据复制到新购云盘上。 
        /// * 用于回滚的快照必须处于NORMAL状态。快照状态可以通过[DescribeSnapshots](/document/product/362/15647)接口查询，见输出参数中SnapshotState字段解释。
        /// * 如果是弹性云盘，则云盘必须处于未挂载状态，云硬盘挂载状态可以通过[DescribeDisks](/document/product/362/16315)接口查询，见Attached字段解释；如果是随实例一起购买的非弹性云盘，则实例必须处于关机状态，实例状态可以通过[DescribeInstancesStatus](/document/product/213/15738)接口查询。
        /// </summary>
        /// <param name="req"><see cref="ApplySnapshotRequest"/></param>
        /// <returns><see cref="ApplySnapshotResponse"/></returns>
        public Task<ApplySnapshotResponse> ApplySnapshot(ApplySnapshotRequest req)
        {
            return InternalRequestAsync<ApplySnapshotResponse>(req, "ApplySnapshot");
        }

        /// <summary>
        /// 本接口（ApplySnapshot）用于回滚快照到原云硬盘。
        /// 
        /// * 仅支持回滚到原云硬盘上。对于数据盘快照，如果您需要复制快照数据到其它云硬盘上，请使用[CreateDisks](/document/product/362/16312)接口创建新的弹性云盘，将快照数据复制到新购云盘上。 
        /// * 用于回滚的快照必须处于NORMAL状态。快照状态可以通过[DescribeSnapshots](/document/product/362/15647)接口查询，见输出参数中SnapshotState字段解释。
        /// * 如果是弹性云盘，则云盘必须处于未挂载状态，云硬盘挂载状态可以通过[DescribeDisks](/document/product/362/16315)接口查询，见Attached字段解释；如果是随实例一起购买的非弹性云盘，则实例必须处于关机状态，实例状态可以通过[DescribeInstancesStatus](/document/product/213/15738)接口查询。
        /// </summary>
        /// <param name="req"><see cref="ApplySnapshotRequest"/></param>
        /// <returns><see cref="ApplySnapshotResponse"/></returns>
        public ApplySnapshotResponse ApplySnapshotSync(ApplySnapshotRequest req)
        {
            return InternalRequestAsync<ApplySnapshotResponse>(req, "ApplySnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ApplySnapshotGroup）用于回滚快照组，将实例恢复到创建快照组时刻的状态。
        /// * 1.可选择快照组全部或部分盘进行回滚；
        /// * 2.如果回滚的盘中包含已挂载的盘，要求这些盘必须挂载在同一实例上，且要求该实例已关机才能回滚；
        /// * 3.回滚为异步操作，接口返回成功不代表回滚成功，可通过调DescribeSnapshotGroups接口查询快照组的状态。
        /// </summary>
        /// <param name="req"><see cref="ApplySnapshotGroupRequest"/></param>
        /// <returns><see cref="ApplySnapshotGroupResponse"/></returns>
        public Task<ApplySnapshotGroupResponse> ApplySnapshotGroup(ApplySnapshotGroupRequest req)
        {
            return InternalRequestAsync<ApplySnapshotGroupResponse>(req, "ApplySnapshotGroup");
        }

        /// <summary>
        /// 本接口（ApplySnapshotGroup）用于回滚快照组，将实例恢复到创建快照组时刻的状态。
        /// * 1.可选择快照组全部或部分盘进行回滚；
        /// * 2.如果回滚的盘中包含已挂载的盘，要求这些盘必须挂载在同一实例上，且要求该实例已关机才能回滚；
        /// * 3.回滚为异步操作，接口返回成功不代表回滚成功，可通过调DescribeSnapshotGroups接口查询快照组的状态。
        /// </summary>
        /// <param name="req"><see cref="ApplySnapshotGroupRequest"/></param>
        /// <returns><see cref="ApplySnapshotGroupResponse"/></returns>
        public ApplySnapshotGroupResponse ApplySnapshotGroupSync(ApplySnapshotGroupRequest req)
        {
            return InternalRequestAsync<ApplySnapshotGroupResponse>(req, "ApplySnapshotGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（AttachDisks）用于挂载云硬盘。
        ///  
        /// * 支持批量操作，将多块云盘挂载到同一云主机。如果多个云盘中存在不允许挂载的云盘，则操作不执行，返回特定的错误码。
        /// * 本接口为异步接口，当挂载云盘的请求成功返回时，表示后台已发起挂载云盘的操作，可通过接口[DescribeDisks](/document/product/362/16315)来查询对应云盘的状态，如果云盘的状态由“ATTACHING”变为“ATTACHED”，则为挂载成功。
        /// </summary>
        /// <param name="req"><see cref="AttachDisksRequest"/></param>
        /// <returns><see cref="AttachDisksResponse"/></returns>
        public Task<AttachDisksResponse> AttachDisks(AttachDisksRequest req)
        {
            return InternalRequestAsync<AttachDisksResponse>(req, "AttachDisks");
        }

        /// <summary>
        /// 本接口（AttachDisks）用于挂载云硬盘。
        ///  
        /// * 支持批量操作，将多块云盘挂载到同一云主机。如果多个云盘中存在不允许挂载的云盘，则操作不执行，返回特定的错误码。
        /// * 本接口为异步接口，当挂载云盘的请求成功返回时，表示后台已发起挂载云盘的操作，可通过接口[DescribeDisks](/document/product/362/16315)来查询对应云盘的状态，如果云盘的状态由“ATTACHING”变为“ATTACHED”，则为挂载成功。
        /// </summary>
        /// <param name="req"><see cref="AttachDisksRequest"/></param>
        /// <returns><see cref="AttachDisksResponse"/></returns>
        public AttachDisksResponse AttachDisksSync(AttachDisksRequest req)
        {
            return InternalRequestAsync<AttachDisksResponse>(req, "AttachDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于挂载一个或多个弹性单副本SSD硬盘到指定的云服务器实例上。仅支持弹性盘类型。
        /// </summary>
        /// <param name="req"><see cref="AttachRemoteDisksRequest"/></param>
        /// <returns><see cref="AttachRemoteDisksResponse"/></returns>
        public Task<AttachRemoteDisksResponse> AttachRemoteDisks(AttachRemoteDisksRequest req)
        {
            return InternalRequestAsync<AttachRemoteDisksResponse>(req, "AttachRemoteDisks");
        }

        /// <summary>
        /// 本接口用于挂载一个或多个弹性单副本SSD硬盘到指定的云服务器实例上。仅支持弹性盘类型。
        /// </summary>
        /// <param name="req"><see cref="AttachRemoteDisksRequest"/></param>
        /// <returns><see cref="AttachRemoteDisksResponse"/></returns>
        public AttachRemoteDisksResponse AttachRemoteDisksSync(AttachRemoteDisksRequest req)
        {
            return InternalRequestAsync<AttachRemoteDisksResponse>(req, "AttachRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（BindAutoSnapshotPolicy）用于绑定云硬盘到指定的定期快照策略。
        /// 
        /// * 每个地域下的定期快照策略配额限制请参考文档[定期快照](/document/product/362/8191)。
        /// * 当已绑定定期快照策略的云硬盘处于未使用状态（即弹性云盘未挂载或非弹性云盘的主机处于关机状态）将不会创建定期快照。
        /// </summary>
        /// <param name="req"><see cref="BindAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="BindAutoSnapshotPolicyResponse"/></returns>
        public Task<BindAutoSnapshotPolicyResponse> BindAutoSnapshotPolicy(BindAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<BindAutoSnapshotPolicyResponse>(req, "BindAutoSnapshotPolicy");
        }

        /// <summary>
        /// 本接口（BindAutoSnapshotPolicy）用于绑定云硬盘到指定的定期快照策略。
        /// 
        /// * 每个地域下的定期快照策略配额限制请参考文档[定期快照](/document/product/362/8191)。
        /// * 当已绑定定期快照策略的云硬盘处于未使用状态（即弹性云盘未挂载或非弹性云盘的主机处于关机状态）将不会创建定期快照。
        /// </summary>
        /// <param name="req"><see cref="BindAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="BindAutoSnapshotPolicyResponse"/></returns>
        public BindAutoSnapshotPolicyResponse BindAutoSnapshotPolicySync(BindAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<BindAutoSnapshotPolicyResponse>(req, "BindAutoSnapshotPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 针对白名单内用户实现自动快照策略的跨账号复制功能
        /// </summary>
        /// <param name="req"><see cref="CopyAutoSnapshotPolicyCrossAccountRequest"/></param>
        /// <returns><see cref="CopyAutoSnapshotPolicyCrossAccountResponse"/></returns>
        public Task<CopyAutoSnapshotPolicyCrossAccountResponse> CopyAutoSnapshotPolicyCrossAccount(CopyAutoSnapshotPolicyCrossAccountRequest req)
        {
            return InternalRequestAsync<CopyAutoSnapshotPolicyCrossAccountResponse>(req, "CopyAutoSnapshotPolicyCrossAccount");
        }

        /// <summary>
        /// 针对白名单内用户实现自动快照策略的跨账号复制功能
        /// </summary>
        /// <param name="req"><see cref="CopyAutoSnapshotPolicyCrossAccountRequest"/></param>
        /// <returns><see cref="CopyAutoSnapshotPolicyCrossAccountResponse"/></returns>
        public CopyAutoSnapshotPolicyCrossAccountResponse CopyAutoSnapshotPolicyCrossAccountSync(CopyAutoSnapshotPolicyCrossAccountRequest req)
        {
            return InternalRequestAsync<CopyAutoSnapshotPolicyCrossAccountResponse>(req, "CopyAutoSnapshotPolicyCrossAccount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CopySnapshotCrossRegions）用于快照跨地域复制。
        /// 
        /// * 本接口为异步接口，当跨地域复制的请求下发成功后会返回一个新的快照ID，此时快照未立即复制到目标地域，可请求目标地域的[DescribeSnapshots](/document/product/362/15647)接口查询新快照的状态，判断是否复制完成。如果快照的状态为“NORMAL”，表示快照复制完成。
        /// * 本接口实现的快照跨地域复制操作将产生跨地域流量，预计2025年第三季度会针对此功能进行商业化计费；请留意后续站内信公告，避免产生预期外扣费。
        /// </summary>
        /// <param name="req"><see cref="CopySnapshotCrossRegionsRequest"/></param>
        /// <returns><see cref="CopySnapshotCrossRegionsResponse"/></returns>
        public Task<CopySnapshotCrossRegionsResponse> CopySnapshotCrossRegions(CopySnapshotCrossRegionsRequest req)
        {
            return InternalRequestAsync<CopySnapshotCrossRegionsResponse>(req, "CopySnapshotCrossRegions");
        }

        /// <summary>
        /// 本接口（CopySnapshotCrossRegions）用于快照跨地域复制。
        /// 
        /// * 本接口为异步接口，当跨地域复制的请求下发成功后会返回一个新的快照ID，此时快照未立即复制到目标地域，可请求目标地域的[DescribeSnapshots](/document/product/362/15647)接口查询新快照的状态，判断是否复制完成。如果快照的状态为“NORMAL”，表示快照复制完成。
        /// * 本接口实现的快照跨地域复制操作将产生跨地域流量，预计2025年第三季度会针对此功能进行商业化计费；请留意后续站内信公告，避免产生预期外扣费。
        /// </summary>
        /// <param name="req"><see cref="CopySnapshotCrossRegionsRequest"/></param>
        /// <returns><see cref="CopySnapshotCrossRegionsResponse"/></returns>
        public CopySnapshotCrossRegionsResponse CopySnapshotCrossRegionsSync(CopySnapshotCrossRegionsRequest req)
        {
            return InternalRequestAsync<CopySnapshotCrossRegionsResponse>(req, "CopySnapshotCrossRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateAutoSnapshotPolicy）用于创建定期快照策略。
        /// 
        /// * 每个地域可创建的定期快照策略数量限制请参考文档[定期快照](/document/product/362/8191)。
        /// * 每个地域可创建的快照有数量和容量的限制，具体请见腾讯云控制台快照页面提示，如果快照超配额，定期快照创建会失败。
        /// </summary>
        /// <param name="req"><see cref="CreateAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="CreateAutoSnapshotPolicyResponse"/></returns>
        public Task<CreateAutoSnapshotPolicyResponse> CreateAutoSnapshotPolicy(CreateAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<CreateAutoSnapshotPolicyResponse>(req, "CreateAutoSnapshotPolicy");
        }

        /// <summary>
        /// 本接口（CreateAutoSnapshotPolicy）用于创建定期快照策略。
        /// 
        /// * 每个地域可创建的定期快照策略数量限制请参考文档[定期快照](/document/product/362/8191)。
        /// * 每个地域可创建的快照有数量和容量的限制，具体请见腾讯云控制台快照页面提示，如果快照超配额，定期快照创建会失败。
        /// </summary>
        /// <param name="req"><see cref="CreateAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="CreateAutoSnapshotPolicyResponse"/></returns>
        public CreateAutoSnapshotPolicyResponse CreateAutoSnapshotPolicySync(CreateAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<CreateAutoSnapshotPolicyResponse>(req, "CreateAutoSnapshotPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为云硬盘创建一个备份点。
        /// </summary>
        /// <param name="req"><see cref="CreateDiskBackupRequest"/></param>
        /// <returns><see cref="CreateDiskBackupResponse"/></returns>
        public Task<CreateDiskBackupResponse> CreateDiskBackup(CreateDiskBackupRequest req)
        {
            return InternalRequestAsync<CreateDiskBackupResponse>(req, "CreateDiskBackup");
        }

        /// <summary>
        /// 为云硬盘创建一个备份点。
        /// </summary>
        /// <param name="req"><see cref="CreateDiskBackupRequest"/></param>
        /// <returns><see cref="CreateDiskBackupResponse"/></returns>
        public CreateDiskBackupResponse CreateDiskBackupSync(CreateDiskBackupRequest req)
        {
            return InternalRequestAsync<CreateDiskBackupResponse>(req, "CreateDiskBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateDisks）用于创建云硬盘。
        /// 
        /// * 预付费云盘的购买会预先扣除本次云盘购买所需金额，在调用本接口前请确保账户余额充足。
        /// * 本接口支持传入数据盘快照来创建云盘，实现将快照数据复制到新购云盘上。
        /// * 本接口为异步接口，当创建请求下发成功后会返回一个新建的云盘ID列表，此时云盘的创建并未立即完成。可以通过调用[DescribeDisks](/document/product/362/16315)接口根据DiskId查询对应云盘，如果能查到云盘，且状态为'UNATTACHED'或'ATTACHED'，则表示创建成功。
        /// </summary>
        /// <param name="req"><see cref="CreateDisksRequest"/></param>
        /// <returns><see cref="CreateDisksResponse"/></returns>
        public Task<CreateDisksResponse> CreateDisks(CreateDisksRequest req)
        {
            return InternalRequestAsync<CreateDisksResponse>(req, "CreateDisks");
        }

        /// <summary>
        /// 本接口（CreateDisks）用于创建云硬盘。
        /// 
        /// * 预付费云盘的购买会预先扣除本次云盘购买所需金额，在调用本接口前请确保账户余额充足。
        /// * 本接口支持传入数据盘快照来创建云盘，实现将快照数据复制到新购云盘上。
        /// * 本接口为异步接口，当创建请求下发成功后会返回一个新建的云盘ID列表，此时云盘的创建并未立即完成。可以通过调用[DescribeDisks](/document/product/362/16315)接口根据DiskId查询对应云盘，如果能查到云盘，且状态为'UNATTACHED'或'ATTACHED'，则表示创建成功。
        /// </summary>
        /// <param name="req"><see cref="CreateDisksRequest"/></param>
        /// <returns><see cref="CreateDisksResponse"/></returns>
        public CreateDisksResponse CreateDisksSync(CreateDisksRequest req)
        {
            return InternalRequestAsync<CreateDisksResponse>(req, "CreateDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建弹性单副本SSD硬盘并自动挂载到指定实例。弹性盘在创建时就需要绑定目标实例，计费回调后由CBS自身完成装箱+挂载的全流程。
        /// </summary>
        /// <param name="req"><see cref="CreateRemoteDisksRequest"/></param>
        /// <returns><see cref="CreateRemoteDisksResponse"/></returns>
        public Task<CreateRemoteDisksResponse> CreateRemoteDisks(CreateRemoteDisksRequest req)
        {
            return InternalRequestAsync<CreateRemoteDisksResponse>(req, "CreateRemoteDisks");
        }

        /// <summary>
        /// 本接口用于创建弹性单副本SSD硬盘并自动挂载到指定实例。弹性盘在创建时就需要绑定目标实例，计费回调后由CBS自身完成装箱+挂载的全流程。
        /// </summary>
        /// <param name="req"><see cref="CreateRemoteDisksRequest"/></param>
        /// <returns><see cref="CreateRemoteDisksResponse"/></returns>
        public CreateRemoteDisksResponse CreateRemoteDisksSync(CreateRemoteDisksRequest req)
        {
            return InternalRequestAsync<CreateRemoteDisksResponse>(req, "CreateRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateSnapshot）用于对指定云盘创建快照。
        /// 
        /// * 只有具有快照能力的云硬盘才能创建快照。云硬盘是否具有快照能力可由[DescribeDisks](/document/product/362/16315)接口查询，见SnapshotAbility字段。
        /// * 可创建快照数量限制见[产品使用限制](https://cloud.tencent.com/doc/product/362/5145)。
        /// * 当前支持将备份点转化为普通快照，转化之后可能会收取快照使用费用，备份点不保留，其占用的备份点配额也将被释放。
        /// </summary>
        /// <param name="req"><see cref="CreateSnapshotRequest"/></param>
        /// <returns><see cref="CreateSnapshotResponse"/></returns>
        public Task<CreateSnapshotResponse> CreateSnapshot(CreateSnapshotRequest req)
        {
            return InternalRequestAsync<CreateSnapshotResponse>(req, "CreateSnapshot");
        }

        /// <summary>
        /// 本接口（CreateSnapshot）用于对指定云盘创建快照。
        /// 
        /// * 只有具有快照能力的云硬盘才能创建快照。云硬盘是否具有快照能力可由[DescribeDisks](/document/product/362/16315)接口查询，见SnapshotAbility字段。
        /// * 可创建快照数量限制见[产品使用限制](https://cloud.tencent.com/doc/product/362/5145)。
        /// * 当前支持将备份点转化为普通快照，转化之后可能会收取快照使用费用，备份点不保留，其占用的备份点配额也将被释放。
        /// </summary>
        /// <param name="req"><see cref="CreateSnapshotRequest"/></param>
        /// <returns><see cref="CreateSnapshotResponse"/></returns>
        public CreateSnapshotResponse CreateSnapshotSync(CreateSnapshotRequest req)
        {
            return InternalRequestAsync<CreateSnapshotResponse>(req, "CreateSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateSnapshotGroup）用于创建快照组。
        /// * 创建快照组的云硬盘列表必须挂载在同一实例上；
        /// * 可选择挂载在实例上的全部或部分盘创建快照组。
        /// </summary>
        /// <param name="req"><see cref="CreateSnapshotGroupRequest"/></param>
        /// <returns><see cref="CreateSnapshotGroupResponse"/></returns>
        public Task<CreateSnapshotGroupResponse> CreateSnapshotGroup(CreateSnapshotGroupRequest req)
        {
            return InternalRequestAsync<CreateSnapshotGroupResponse>(req, "CreateSnapshotGroup");
        }

        /// <summary>
        /// 本接口（CreateSnapshotGroup）用于创建快照组。
        /// * 创建快照组的云硬盘列表必须挂载在同一实例上；
        /// * 可选择挂载在实例上的全部或部分盘创建快照组。
        /// </summary>
        /// <param name="req"><see cref="CreateSnapshotGroupRequest"/></param>
        /// <returns><see cref="CreateSnapshotGroupResponse"/></returns>
        public CreateSnapshotGroupResponse CreateSnapshotGroupSync(CreateSnapshotGroupRequest req)
        {
            return InternalRequestAsync<CreateSnapshotGroupResponse>(req, "CreateSnapshotGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteAutoSnapshotPolicies）用于删除定期快照策略。
        /// 
        /// *  支持批量操作。如果多个定期快照策略存在无法删除的，则操作不执行，以特定错误码返回。
        /// </summary>
        /// <param name="req"><see cref="DeleteAutoSnapshotPoliciesRequest"/></param>
        /// <returns><see cref="DeleteAutoSnapshotPoliciesResponse"/></returns>
        public Task<DeleteAutoSnapshotPoliciesResponse> DeleteAutoSnapshotPolicies(DeleteAutoSnapshotPoliciesRequest req)
        {
            return InternalRequestAsync<DeleteAutoSnapshotPoliciesResponse>(req, "DeleteAutoSnapshotPolicies");
        }

        /// <summary>
        /// 本接口（DeleteAutoSnapshotPolicies）用于删除定期快照策略。
        /// 
        /// *  支持批量操作。如果多个定期快照策略存在无法删除的，则操作不执行，以特定错误码返回。
        /// </summary>
        /// <param name="req"><see cref="DeleteAutoSnapshotPoliciesRequest"/></param>
        /// <returns><see cref="DeleteAutoSnapshotPoliciesResponse"/></returns>
        public DeleteAutoSnapshotPoliciesResponse DeleteAutoSnapshotPoliciesSync(DeleteAutoSnapshotPoliciesRequest req)
        {
            return InternalRequestAsync<DeleteAutoSnapshotPoliciesResponse>(req, "DeleteAutoSnapshotPolicies")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除指定的云硬盘备份点。
        /// </summary>
        /// <param name="req"><see cref="DeleteDiskBackupsRequest"/></param>
        /// <returns><see cref="DeleteDiskBackupsResponse"/></returns>
        public Task<DeleteDiskBackupsResponse> DeleteDiskBackups(DeleteDiskBackupsRequest req)
        {
            return InternalRequestAsync<DeleteDiskBackupsResponse>(req, "DeleteDiskBackups");
        }

        /// <summary>
        /// 批量删除指定的云硬盘备份点。
        /// </summary>
        /// <param name="req"><see cref="DeleteDiskBackupsRequest"/></param>
        /// <returns><see cref="DeleteDiskBackupsResponse"/></returns>
        public DeleteDiskBackupsResponse DeleteDiskBackupsSync(DeleteDiskBackupsRequest req)
        {
            return InternalRequestAsync<DeleteDiskBackupsResponse>(req, "DeleteDiskBackups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DeleteDiskSecurityConfigurations)用于删除用户云盘安全配置
        /// </summary>
        /// <param name="req"><see cref="DeleteDiskSecurityConfigurationsRequest"/></param>
        /// <returns><see cref="DeleteDiskSecurityConfigurationsResponse"/></returns>
        public Task<DeleteDiskSecurityConfigurationsResponse> DeleteDiskSecurityConfigurations(DeleteDiskSecurityConfigurationsRequest req)
        {
            return InternalRequestAsync<DeleteDiskSecurityConfigurationsResponse>(req, "DeleteDiskSecurityConfigurations");
        }

        /// <summary>
        /// 本接口(DeleteDiskSecurityConfigurations)用于删除用户云盘安全配置
        /// </summary>
        /// <param name="req"><see cref="DeleteDiskSecurityConfigurationsRequest"/></param>
        /// <returns><see cref="DeleteDiskSecurityConfigurationsResponse"/></returns>
        public DeleteDiskSecurityConfigurationsResponse DeleteDiskSecurityConfigurationsSync(DeleteDiskSecurityConfigurationsRequest req)
        {
            return InternalRequestAsync<DeleteDiskSecurityConfigurationsResponse>(req, "DeleteDiskSecurityConfigurations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteSnapshotGroup）用于删除快照组，一次调用仅支持删除一个快照组。
        /// * 默认会删除快照组内的所有快照；
        /// * 如果快照组内的快照有关联镜像，则删除失败，所有快照均不会删除；如果需要同时删除快照绑定的镜像，可传入参数DeleteBindImages等于true。
        /// </summary>
        /// <param name="req"><see cref="DeleteSnapshotGroupRequest"/></param>
        /// <returns><see cref="DeleteSnapshotGroupResponse"/></returns>
        public Task<DeleteSnapshotGroupResponse> DeleteSnapshotGroup(DeleteSnapshotGroupRequest req)
        {
            return InternalRequestAsync<DeleteSnapshotGroupResponse>(req, "DeleteSnapshotGroup");
        }

        /// <summary>
        /// 本接口（DeleteSnapshotGroup）用于删除快照组，一次调用仅支持删除一个快照组。
        /// * 默认会删除快照组内的所有快照；
        /// * 如果快照组内的快照有关联镜像，则删除失败，所有快照均不会删除；如果需要同时删除快照绑定的镜像，可传入参数DeleteBindImages等于true。
        /// </summary>
        /// <param name="req"><see cref="DeleteSnapshotGroupRequest"/></param>
        /// <returns><see cref="DeleteSnapshotGroupResponse"/></returns>
        public DeleteSnapshotGroupResponse DeleteSnapshotGroupSync(DeleteSnapshotGroupRequest req)
        {
            return InternalRequestAsync<DeleteSnapshotGroupResponse>(req, "DeleteSnapshotGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteSnapshots）用于删除快照。
        /// 
        /// * 快照必须处于NORMAL状态，快照状态可以通过[DescribeSnapshots](/document/product/362/15647)接口查询，见输出参数中SnapshotState字段解释。
        /// * 支持批量操作。如果多个快照存在无法删除的快照，则操作不执行，以特定的错误码返回。
        /// </summary>
        /// <param name="req"><see cref="DeleteSnapshotsRequest"/></param>
        /// <returns><see cref="DeleteSnapshotsResponse"/></returns>
        public Task<DeleteSnapshotsResponse> DeleteSnapshots(DeleteSnapshotsRequest req)
        {
            return InternalRequestAsync<DeleteSnapshotsResponse>(req, "DeleteSnapshots");
        }

        /// <summary>
        /// 本接口（DeleteSnapshots）用于删除快照。
        /// 
        /// * 快照必须处于NORMAL状态，快照状态可以通过[DescribeSnapshots](/document/product/362/15647)接口查询，见输出参数中SnapshotState字段解释。
        /// * 支持批量操作。如果多个快照存在无法删除的快照，则操作不执行，以特定的错误码返回。
        /// </summary>
        /// <param name="req"><see cref="DeleteSnapshotsRequest"/></param>
        /// <returns><see cref="DeleteSnapshotsResponse"/></returns>
        public DeleteSnapshotsResponse DeleteSnapshotsSync(DeleteSnapshotsRequest req)
        {
            return InternalRequestAsync<DeleteSnapshotsResponse>(req, "DeleteSnapshots")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAutoSnapshotPolicies）用于查询定期快照策略。
        /// 
        /// * 可以根据定期快照策略ID、名称或者状态等信息来查询定期快照策略的详细信息，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的定期快照策略表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoSnapshotPoliciesRequest"/></param>
        /// <returns><see cref="DescribeAutoSnapshotPoliciesResponse"/></returns>
        public Task<DescribeAutoSnapshotPoliciesResponse> DescribeAutoSnapshotPolicies(DescribeAutoSnapshotPoliciesRequest req)
        {
            return InternalRequestAsync<DescribeAutoSnapshotPoliciesResponse>(req, "DescribeAutoSnapshotPolicies");
        }

        /// <summary>
        /// 本接口（DescribeAutoSnapshotPolicies）用于查询定期快照策略。
        /// 
        /// * 可以根据定期快照策略ID、名称或者状态等信息来查询定期快照策略的详细信息，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的定期快照策略表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoSnapshotPoliciesRequest"/></param>
        /// <returns><see cref="DescribeAutoSnapshotPoliciesResponse"/></returns>
        public DescribeAutoSnapshotPoliciesResponse DescribeAutoSnapshotPoliciesSync(DescribeAutoSnapshotPoliciesRequest req)
        {
            return InternalRequestAsync<DescribeAutoSnapshotPoliciesResponse>(req, "DescribeAutoSnapshotPolicies")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云服务器独享集群云硬盘统计信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDedicatedClusterDiskStatisticsRequest"/></param>
        /// <returns><see cref="DescribeDedicatedClusterDiskStatisticsResponse"/></returns>
        public Task<DescribeDedicatedClusterDiskStatisticsResponse> DescribeDedicatedClusterDiskStatistics(DescribeDedicatedClusterDiskStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeDedicatedClusterDiskStatisticsResponse>(req, "DescribeDedicatedClusterDiskStatistics");
        }

        /// <summary>
        /// 查询云服务器独享集群云硬盘统计信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDedicatedClusterDiskStatisticsRequest"/></param>
        /// <returns><see cref="DescribeDedicatedClusterDiskStatisticsResponse"/></returns>
        public DescribeDedicatedClusterDiskStatisticsResponse DescribeDedicatedClusterDiskStatisticsSync(DescribeDedicatedClusterDiskStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeDedicatedClusterDiskStatisticsResponse>(req, "DescribeDedicatedClusterDiskStatistics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDiskAssociatedAutoSnapshotPolicy）用于查询云盘绑定的定期快照策略。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskAssociatedAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="DescribeDiskAssociatedAutoSnapshotPolicyResponse"/></returns>
        public Task<DescribeDiskAssociatedAutoSnapshotPolicyResponse> DescribeDiskAssociatedAutoSnapshotPolicy(DescribeDiskAssociatedAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<DescribeDiskAssociatedAutoSnapshotPolicyResponse>(req, "DescribeDiskAssociatedAutoSnapshotPolicy");
        }

        /// <summary>
        /// 本接口（DescribeDiskAssociatedAutoSnapshotPolicy）用于查询云盘绑定的定期快照策略。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskAssociatedAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="DescribeDiskAssociatedAutoSnapshotPolicyResponse"/></returns>
        public DescribeDiskAssociatedAutoSnapshotPolicyResponse DescribeDiskAssociatedAutoSnapshotPolicySync(DescribeDiskAssociatedAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<DescribeDiskAssociatedAutoSnapshotPolicyResponse>(req, "DescribeDiskAssociatedAutoSnapshotPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDiskBackups）用于查询备份点的详细信息。
        /// 
        /// 根据备份点ID、创建备份点的云硬盘ID、创建备份点的云硬盘类型等对结果进行过滤，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器Filter。
        /// 如果参数为空，返回当前用户一定数量（Limit所指定的数量，默认为20）的备份点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskBackupsRequest"/></param>
        /// <returns><see cref="DescribeDiskBackupsResponse"/></returns>
        public Task<DescribeDiskBackupsResponse> DescribeDiskBackups(DescribeDiskBackupsRequest req)
        {
            return InternalRequestAsync<DescribeDiskBackupsResponse>(req, "DescribeDiskBackups");
        }

        /// <summary>
        /// 本接口（DescribeDiskBackups）用于查询备份点的详细信息。
        /// 
        /// 根据备份点ID、创建备份点的云硬盘ID、创建备份点的云硬盘类型等对结果进行过滤，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器Filter。
        /// 如果参数为空，返回当前用户一定数量（Limit所指定的数量，默认为20）的备份点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskBackupsRequest"/></param>
        /// <returns><see cref="DescribeDiskBackupsResponse"/></returns>
        public DescribeDiskBackupsResponse DescribeDiskBackupsSync(DescribeDiskBackupsRequest req)
        {
            return InternalRequestAsync<DescribeDiskBackupsResponse>(req, "DescribeDiskBackups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDiskConfigQuota）用于查询云硬盘配额。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskConfigQuotaRequest"/></param>
        /// <returns><see cref="DescribeDiskConfigQuotaResponse"/></returns>
        public Task<DescribeDiskConfigQuotaResponse> DescribeDiskConfigQuota(DescribeDiskConfigQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDiskConfigQuotaResponse>(req, "DescribeDiskConfigQuota");
        }

        /// <summary>
        /// 本接口（DescribeDiskConfigQuota）用于查询云硬盘配额。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskConfigQuotaRequest"/></param>
        /// <returns><see cref="DescribeDiskConfigQuotaResponse"/></returns>
        public DescribeDiskConfigQuotaResponse DescribeDiskConfigQuotaSync(DescribeDiskConfigQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDiskConfigQuotaResponse>(req, "DescribeDiskConfigQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeDiskSecurityConfigurations)用来查询用户云硬盘安全配置
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskSecurityConfigurationsRequest"/></param>
        /// <returns><see cref="DescribeDiskSecurityConfigurationsResponse"/></returns>
        public Task<DescribeDiskSecurityConfigurationsResponse> DescribeDiskSecurityConfigurations(DescribeDiskSecurityConfigurationsRequest req)
        {
            return InternalRequestAsync<DescribeDiskSecurityConfigurationsResponse>(req, "DescribeDiskSecurityConfigurations");
        }

        /// <summary>
        /// 本接口(DescribeDiskSecurityConfigurations)用来查询用户云硬盘安全配置
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskSecurityConfigurationsRequest"/></param>
        /// <returns><see cref="DescribeDiskSecurityConfigurationsResponse"/></returns>
        public DescribeDiskSecurityConfigurationsResponse DescribeDiskSecurityConfigurationsSync(DescribeDiskSecurityConfigurationsRequest req)
        {
            return InternalRequestAsync<DescribeDiskSecurityConfigurationsResponse>(req, "DescribeDiskSecurityConfigurations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDiskStoragePool）查询用户的云硬盘独享集群列表。
        /// 
        /// * 可以根据独享集群ID(CdcId)、可用区(zone)等信息来查询和过滤云硬盘独享集群详细信息，不同的过滤条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的云硬盘独享集群列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskStoragePoolRequest"/></param>
        /// <returns><see cref="DescribeDiskStoragePoolResponse"/></returns>
        public Task<DescribeDiskStoragePoolResponse> DescribeDiskStoragePool(DescribeDiskStoragePoolRequest req)
        {
            return InternalRequestAsync<DescribeDiskStoragePoolResponse>(req, "DescribeDiskStoragePool");
        }

        /// <summary>
        /// 本接口（DescribeDiskStoragePool）查询用户的云硬盘独享集群列表。
        /// 
        /// * 可以根据独享集群ID(CdcId)、可用区(zone)等信息来查询和过滤云硬盘独享集群详细信息，不同的过滤条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的云硬盘独享集群列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDiskStoragePoolRequest"/></param>
        /// <returns><see cref="DescribeDiskStoragePoolResponse"/></returns>
        public DescribeDiskStoragePoolResponse DescribeDiskStoragePoolSync(DescribeDiskStoragePoolRequest req)
        {
            return InternalRequestAsync<DescribeDiskStoragePoolResponse>(req, "DescribeDiskStoragePool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDisks）用于查询云硬盘列表。
        /// 
        /// * 可以根据云硬盘ID、云硬盘类型或者云硬盘状态等信息来查询云硬盘的详细信息，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的云硬盘列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDisksRequest"/></param>
        /// <returns><see cref="DescribeDisksResponse"/></returns>
        public Task<DescribeDisksResponse> DescribeDisks(DescribeDisksRequest req)
        {
            return InternalRequestAsync<DescribeDisksResponse>(req, "DescribeDisks");
        }

        /// <summary>
        /// 本接口（DescribeDisks）用于查询云硬盘列表。
        /// 
        /// * 可以根据云硬盘ID、云硬盘类型或者云硬盘状态等信息来查询云硬盘的详细信息，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的云硬盘列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDisksRequest"/></param>
        /// <returns><see cref="DescribeDisksResponse"/></returns>
        public DescribeDisksResponse DescribeDisksSync(DescribeDisksRequest req)
        {
            return InternalRequestAsync<DescribeDisksResponse>(req, "DescribeDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstancesDiskNum）用于查询实例已挂载云硬盘数量。
        /// 
        /// * 支持批量操作，当传入多个云服务器实例ID，返回结果会分别列出每个云服务器挂载的云硬盘数量。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesDiskNumRequest"/></param>
        /// <returns><see cref="DescribeInstancesDiskNumResponse"/></returns>
        public Task<DescribeInstancesDiskNumResponse> DescribeInstancesDiskNum(DescribeInstancesDiskNumRequest req)
        {
            return InternalRequestAsync<DescribeInstancesDiskNumResponse>(req, "DescribeInstancesDiskNum");
        }

        /// <summary>
        /// 本接口（DescribeInstancesDiskNum）用于查询实例已挂载云硬盘数量。
        /// 
        /// * 支持批量操作，当传入多个云服务器实例ID，返回结果会分别列出每个云服务器挂载的云硬盘数量。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesDiskNumRequest"/></param>
        /// <returns><see cref="DescribeInstancesDiskNumResponse"/></returns>
        public DescribeInstancesDiskNumResponse DescribeInstancesDiskNumSync(DescribeInstancesDiskNumRequest req)
        {
            return InternalRequestAsync<DescribeInstancesDiskNumResponse>(req, "DescribeInstancesDiskNum")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询单副本SSD硬盘机型搭配配额。可根据机型族、机型规格、可用区、付费方式等条件过滤查询结果。
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteDiskConfigQuotaRequest"/></param>
        /// <returns><see cref="DescribeRemoteDiskConfigQuotaResponse"/></returns>
        public Task<DescribeRemoteDiskConfigQuotaResponse> DescribeRemoteDiskConfigQuota(DescribeRemoteDiskConfigQuotaRequest req)
        {
            return InternalRequestAsync<DescribeRemoteDiskConfigQuotaResponse>(req, "DescribeRemoteDiskConfigQuota");
        }

        /// <summary>
        /// 本接口用于查询单副本SSD硬盘机型搭配配额。可根据机型族、机型规格、可用区、付费方式等条件过滤查询结果。
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteDiskConfigQuotaRequest"/></param>
        /// <returns><see cref="DescribeRemoteDiskConfigQuotaResponse"/></returns>
        public DescribeRemoteDiskConfigQuotaResponse DescribeRemoteDiskConfigQuotaSync(DescribeRemoteDiskConfigQuotaRequest req)
        {
            return InternalRequestAsync<DescribeRemoteDiskConfigQuotaResponse>(req, "DescribeRemoteDiskConfigQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询已购买的单副本SSD硬盘列表。可根据单副本SSD硬盘ID、类型、状态等条件过滤查询结果。
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteDisksRequest"/></param>
        /// <returns><see cref="DescribeRemoteDisksResponse"/></returns>
        public Task<DescribeRemoteDisksResponse> DescribeRemoteDisks(DescribeRemoteDisksRequest req)
        {
            return InternalRequestAsync<DescribeRemoteDisksResponse>(req, "DescribeRemoteDisks");
        }

        /// <summary>
        /// 本接口用于查询已购买的单副本SSD硬盘列表。可根据单副本SSD硬盘ID、类型、状态等条件过滤查询结果。
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteDisksRequest"/></param>
        /// <returns><see cref="DescribeRemoteDisksResponse"/></returns>
        public DescribeRemoteDisksResponse DescribeRemoteDisksSync(DescribeRemoteDisksRequest req)
        {
            return InternalRequestAsync<DescribeRemoteDisksResponse>(req, "DescribeRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询一个或多个单副本SSD硬盘的操作限制列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteDisksDeniedActionsRequest"/></param>
        /// <returns><see cref="DescribeRemoteDisksDeniedActionsResponse"/></returns>
        public Task<DescribeRemoteDisksDeniedActionsResponse> DescribeRemoteDisksDeniedActions(DescribeRemoteDisksDeniedActionsRequest req)
        {
            return InternalRequestAsync<DescribeRemoteDisksDeniedActionsResponse>(req, "DescribeRemoteDisksDeniedActions");
        }

        /// <summary>
        /// 本接口用于查询一个或多个单副本SSD硬盘的操作限制列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteDisksDeniedActionsRequest"/></param>
        /// <returns><see cref="DescribeRemoteDisksDeniedActionsResponse"/></returns>
        public DescribeRemoteDisksDeniedActionsResponse DescribeRemoteDisksDeniedActionsSync(DescribeRemoteDisksDeniedActionsRequest req)
        {
            return InternalRequestAsync<DescribeRemoteDisksDeniedActionsResponse>(req, "DescribeRemoteDisksDeniedActions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSnapshotGroups）用于查询快照组列表。
        /// * 可以根据快照组ID、快照组状态、快照组关联的快照ID等来查询快照组列表，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的快照组列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotGroupsRequest"/></param>
        /// <returns><see cref="DescribeSnapshotGroupsResponse"/></returns>
        public Task<DescribeSnapshotGroupsResponse> DescribeSnapshotGroups(DescribeSnapshotGroupsRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotGroupsResponse>(req, "DescribeSnapshotGroups");
        }

        /// <summary>
        /// 本接口（DescribeSnapshotGroups）用于查询快照组列表。
        /// * 可以根据快照组ID、快照组状态、快照组关联的快照ID等来查询快照组列表，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// * 如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的快照组列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotGroupsRequest"/></param>
        /// <returns><see cref="DescribeSnapshotGroupsResponse"/></returns>
        public DescribeSnapshotGroupsResponse DescribeSnapshotGroupsSync(DescribeSnapshotGroupsRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotGroupsResponse>(req, "DescribeSnapshotGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于查询用户快照使用概览，包括快照总容量、计费容量等信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotOverviewRequest"/></param>
        /// <returns><see cref="DescribeSnapshotOverviewResponse"/></returns>
        public Task<DescribeSnapshotOverviewResponse> DescribeSnapshotOverview(DescribeSnapshotOverviewRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotOverviewResponse>(req, "DescribeSnapshotOverview");
        }

        /// <summary>
        /// 该接口用于查询用户快照使用概览，包括快照总容量、计费容量等信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotOverviewRequest"/></param>
        /// <returns><see cref="DescribeSnapshotOverviewResponse"/></returns>
        public DescribeSnapshotOverviewResponse DescribeSnapshotOverviewSync(DescribeSnapshotOverviewRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotOverviewResponse>(req, "DescribeSnapshotOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSnapshotSharePermission）用于查询快照的分享信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotSharePermissionRequest"/></param>
        /// <returns><see cref="DescribeSnapshotSharePermissionResponse"/></returns>
        public Task<DescribeSnapshotSharePermissionResponse> DescribeSnapshotSharePermission(DescribeSnapshotSharePermissionRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotSharePermissionResponse>(req, "DescribeSnapshotSharePermission");
        }

        /// <summary>
        /// 本接口（DescribeSnapshotSharePermission）用于查询快照的分享信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotSharePermissionRequest"/></param>
        /// <returns><see cref="DescribeSnapshotSharePermissionResponse"/></returns>
        public DescribeSnapshotSharePermissionResponse DescribeSnapshotSharePermissionSync(DescribeSnapshotSharePermissionRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotSharePermissionResponse>(req, "DescribeSnapshotSharePermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSnapshots）用于查询快照的详细信息。
        /// 
        /// * 根据快照ID、创建快照的云硬盘ID、创建快照的云硬盘类型等对结果进行过滤，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// *  如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的快照列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotsRequest"/></param>
        /// <returns><see cref="DescribeSnapshotsResponse"/></returns>
        public Task<DescribeSnapshotsResponse> DescribeSnapshots(DescribeSnapshotsRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotsResponse>(req, "DescribeSnapshots");
        }

        /// <summary>
        /// 本接口（DescribeSnapshots）用于查询快照的详细信息。
        /// 
        /// * 根据快照ID、创建快照的云硬盘ID、创建快照的云硬盘类型等对结果进行过滤，不同条件之间为与(AND)的关系，过滤信息详细请见过滤器`Filter`。
        /// *  如果参数为空，返回当前用户一定数量（`Limit`所指定的数量，默认为20）的快照列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotsRequest"/></param>
        /// <returns><see cref="DescribeSnapshotsResponse"/></returns>
        public DescribeSnapshotsResponse DescribeSnapshotsSync(DescribeSnapshotsRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotsResponse>(req, "DescribeSnapshots")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DetachDisks）用于卸载云硬盘。
        /// 
        /// * 支持批量操作，卸载挂载在同一主机上的多块云盘。如果多块云盘中存在不允许卸载的云盘，则操作不执行，返回特定的错误码。
        /// * 本接口为异步接口，当请求成功返回时，云盘并未立即从主机卸载，可通过接口[DescribeDisks](/document/product/362/16315)来查询对应云盘的状态，如果云盘的状态由“ATTACHED”变为“UNATTACHED”，则为卸载成功。
        /// </summary>
        /// <param name="req"><see cref="DetachDisksRequest"/></param>
        /// <returns><see cref="DetachDisksResponse"/></returns>
        public Task<DetachDisksResponse> DetachDisks(DetachDisksRequest req)
        {
            return InternalRequestAsync<DetachDisksResponse>(req, "DetachDisks");
        }

        /// <summary>
        /// 本接口（DetachDisks）用于卸载云硬盘。
        /// 
        /// * 支持批量操作，卸载挂载在同一主机上的多块云盘。如果多块云盘中存在不允许卸载的云盘，则操作不执行，返回特定的错误码。
        /// * 本接口为异步接口，当请求成功返回时，云盘并未立即从主机卸载，可通过接口[DescribeDisks](/document/product/362/16315)来查询对应云盘的状态，如果云盘的状态由“ATTACHED”变为“UNATTACHED”，则为卸载成功。
        /// </summary>
        /// <param name="req"><see cref="DetachDisksRequest"/></param>
        /// <returns><see cref="DetachDisksResponse"/></returns>
        public DetachDisksResponse DetachDisksSync(DetachDisksRequest req)
        {
            return InternalRequestAsync<DetachDisksResponse>(req, "DetachDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于从云服务器实例上卸载一个或多个弹性单副本SSD硬盘。仅支持弹性盘类型。
        /// </summary>
        /// <param name="req"><see cref="DetachRemoteDisksRequest"/></param>
        /// <returns><see cref="DetachRemoteDisksResponse"/></returns>
        public Task<DetachRemoteDisksResponse> DetachRemoteDisks(DetachRemoteDisksRequest req)
        {
            return InternalRequestAsync<DetachRemoteDisksResponse>(req, "DetachRemoteDisks");
        }

        /// <summary>
        /// 本接口用于从云服务器实例上卸载一个或多个弹性单副本SSD硬盘。仅支持弹性盘类型。
        /// </summary>
        /// <param name="req"><see cref="DetachRemoteDisksRequest"/></param>
        /// <returns><see cref="DetachRemoteDisksResponse"/></returns>
        public DetachRemoteDisksResponse DetachRemoteDisksSync(DetachRemoteDisksRequest req)
        {
            return InternalRequestAsync<DetachRemoteDisksResponse>(req, "DetachRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为进一步规范化API命名，该接口决定预下线，新接口命名为：DescribeSnapshotOverview
        /// 
        /// 获取快照概览信息
        /// </summary>
        /// <param name="req"><see cref="GetSnapOverviewRequest"/></param>
        /// <returns><see cref="GetSnapOverviewResponse"/></returns>
        public Task<GetSnapOverviewResponse> GetSnapOverview(GetSnapOverviewRequest req)
        {
            return InternalRequestAsync<GetSnapOverviewResponse>(req, "GetSnapOverview");
        }

        /// <summary>
        /// 为进一步规范化API命名，该接口决定预下线，新接口命名为：DescribeSnapshotOverview
        /// 
        /// 获取快照概览信息
        /// </summary>
        /// <param name="req"><see cref="GetSnapOverviewRequest"/></param>
        /// <returns><see cref="GetSnapOverviewResponse"/></returns>
        public GetSnapOverviewResponse GetSnapOverviewSync(GetSnapOverviewRequest req)
        {
            return InternalRequestAsync<GetSnapOverviewResponse>(req, "GetSnapOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重新初始化云硬盘至云硬盘初始创建时的状态。使用云硬盘的重新初始化功能时需要注意以下4点：
        /// 1. 如果云硬盘是由快照创建的，则重新初始化会通过此快照重新回滚此云硬盘，即将云硬盘恢复为与快照一致的状态；
        /// 2. 如果云硬盘不是通过快照创建的，则重新初始化会清空此云硬盘的数据；请在重新初始化云硬盘前检查并备份必要的数据；
        /// 3. 当前仅未挂载的、非共享属性的数据盘云硬盘支持重新初始化；
        /// 4. 当创建此云硬盘的原始快照被删除时，不再支持重新初始化此云硬盘。
        /// </summary>
        /// <param name="req"><see cref="InitializeDisksRequest"/></param>
        /// <returns><see cref="InitializeDisksResponse"/></returns>
        public Task<InitializeDisksResponse> InitializeDisks(InitializeDisksRequest req)
        {
            return InternalRequestAsync<InitializeDisksResponse>(req, "InitializeDisks");
        }

        /// <summary>
        /// 重新初始化云硬盘至云硬盘初始创建时的状态。使用云硬盘的重新初始化功能时需要注意以下4点：
        /// 1. 如果云硬盘是由快照创建的，则重新初始化会通过此快照重新回滚此云硬盘，即将云硬盘恢复为与快照一致的状态；
        /// 2. 如果云硬盘不是通过快照创建的，则重新初始化会清空此云硬盘的数据；请在重新初始化云硬盘前检查并备份必要的数据；
        /// 3. 当前仅未挂载的、非共享属性的数据盘云硬盘支持重新初始化；
        /// 4. 当创建此云硬盘的原始快照被删除时，不再支持重新初始化此云硬盘。
        /// </summary>
        /// <param name="req"><see cref="InitializeDisksRequest"/></param>
        /// <returns><see cref="InitializeDisksResponse"/></returns>
        public InitializeDisksResponse InitializeDisksSync(InitializeDisksRequest req)
        {
            return InternalRequestAsync<InitializeDisksResponse>(req, "InitializeDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于查询创建弹性单副本SSD硬盘的价格。支持预付费和后付费两种计费类型的询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceCreateRemoteDisksRequest"/></param>
        /// <returns><see cref="InquirePriceCreateRemoteDisksResponse"/></returns>
        public Task<InquirePriceCreateRemoteDisksResponse> InquirePriceCreateRemoteDisks(InquirePriceCreateRemoteDisksRequest req)
        {
            return InternalRequestAsync<InquirePriceCreateRemoteDisksResponse>(req, "InquirePriceCreateRemoteDisks");
        }

        /// <summary>
        /// 该接口用于查询创建弹性单副本SSD硬盘的价格。支持预付费和后付费两种计费类型的询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceCreateRemoteDisksRequest"/></param>
        /// <returns><see cref="InquirePriceCreateRemoteDisksResponse"/></returns>
        public InquirePriceCreateRemoteDisksResponse InquirePriceCreateRemoteDisksSync(InquirePriceCreateRemoteDisksRequest req)
        {
            return InternalRequestAsync<InquirePriceCreateRemoteDisksResponse>(req, "InquirePriceCreateRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquirePricePriceModifyDiskBackupQuota）用于修改云硬盘备份点配额询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyDiskBackupQuotaRequest"/></param>
        /// <returns><see cref="InquirePriceModifyDiskBackupQuotaResponse"/></returns>
        public Task<InquirePriceModifyDiskBackupQuotaResponse> InquirePriceModifyDiskBackupQuota(InquirePriceModifyDiskBackupQuotaRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyDiskBackupQuotaResponse>(req, "InquirePriceModifyDiskBackupQuota");
        }

        /// <summary>
        /// 本接口（InquirePricePriceModifyDiskBackupQuota）用于修改云硬盘备份点配额询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyDiskBackupQuotaRequest"/></param>
        /// <returns><see cref="InquirePriceModifyDiskBackupQuotaResponse"/></returns>
        public InquirePriceModifyDiskBackupQuotaResponse InquirePriceModifyDiskBackupQuotaSync(InquirePriceModifyDiskBackupQuotaRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyDiskBackupQuotaResponse>(req, "InquirePriceModifyDiskBackupQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquirePriceModifyDiskExtraPerformance）用于调整云硬盘额外性能询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyDiskExtraPerformanceRequest"/></param>
        /// <returns><see cref="InquirePriceModifyDiskExtraPerformanceResponse"/></returns>
        public Task<InquirePriceModifyDiskExtraPerformanceResponse> InquirePriceModifyDiskExtraPerformance(InquirePriceModifyDiskExtraPerformanceRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyDiskExtraPerformanceResponse>(req, "InquirePriceModifyDiskExtraPerformance");
        }

        /// <summary>
        /// 本接口（InquirePriceModifyDiskExtraPerformance）用于调整云硬盘额外性能询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyDiskExtraPerformanceRequest"/></param>
        /// <returns><see cref="InquirePriceModifyDiskExtraPerformanceResponse"/></returns>
        public InquirePriceModifyDiskExtraPerformanceResponse InquirePriceModifyDiskExtraPerformanceSync(InquirePriceModifyDiskExtraPerformanceRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyDiskExtraPerformanceResponse>(req, "InquirePriceModifyDiskExtraPerformance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于查询续费弹性单副本SSD硬盘的价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRenewRemoteDisksRequest"/></param>
        /// <returns><see cref="InquirePriceRenewRemoteDisksResponse"/></returns>
        public Task<InquirePriceRenewRemoteDisksResponse> InquirePriceRenewRemoteDisks(InquirePriceRenewRemoteDisksRequest req)
        {
            return InternalRequestAsync<InquirePriceRenewRemoteDisksResponse>(req, "InquirePriceRenewRemoteDisks");
        }

        /// <summary>
        /// 该接口用于查询续费弹性单副本SSD硬盘的价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRenewRemoteDisksRequest"/></param>
        /// <returns><see cref="InquirePriceRenewRemoteDisksResponse"/></returns>
        public InquirePriceRenewRemoteDisksResponse InquirePriceRenewRemoteDisksSync(InquirePriceRenewRemoteDisksRequest req)
        {
            return InternalRequestAsync<InquirePriceRenewRemoteDisksResponse>(req, "InquirePriceRenewRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquiryPriceCreateDisks）用于创建云硬盘询价。
        /// 
        /// * 支持查询创建多块云硬盘的价格，此时返回结果为总价格。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceCreateDisksRequest"/></param>
        /// <returns><see cref="InquiryPriceCreateDisksResponse"/></returns>
        public Task<InquiryPriceCreateDisksResponse> InquiryPriceCreateDisks(InquiryPriceCreateDisksRequest req)
        {
            return InternalRequestAsync<InquiryPriceCreateDisksResponse>(req, "InquiryPriceCreateDisks");
        }

        /// <summary>
        /// 本接口（InquiryPriceCreateDisks）用于创建云硬盘询价。
        /// 
        /// * 支持查询创建多块云硬盘的价格，此时返回结果为总价格。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceCreateDisksRequest"/></param>
        /// <returns><see cref="InquiryPriceCreateDisksResponse"/></returns>
        public InquiryPriceCreateDisksResponse InquiryPriceCreateDisksSync(InquiryPriceCreateDisksRequest req)
        {
            return InternalRequestAsync<InquiryPriceCreateDisksResponse>(req, "InquiryPriceCreateDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquiryPriceRenewDisks）用于续费云硬盘询价。
        /// 
        /// * 只支持查询预付费模式的弹性云盘续费价格。
        /// * 支持与挂载实例一起续费的场景，需要在[DiskChargePrepaid](/document/product/362/15669#DiskChargePrepaid)参数中指定CurInstanceDeadline，此时会按对齐到实例续费后的到期时间来续费询价。
        /// * 支持为多块云盘指定不同的续费时长，此时返回的价格为多块云盘续费的总价格。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceRenewDisksRequest"/></param>
        /// <returns><see cref="InquiryPriceRenewDisksResponse"/></returns>
        public Task<InquiryPriceRenewDisksResponse> InquiryPriceRenewDisks(InquiryPriceRenewDisksRequest req)
        {
            return InternalRequestAsync<InquiryPriceRenewDisksResponse>(req, "InquiryPriceRenewDisks");
        }

        /// <summary>
        /// 本接口（InquiryPriceRenewDisks）用于续费云硬盘询价。
        /// 
        /// * 只支持查询预付费模式的弹性云盘续费价格。
        /// * 支持与挂载实例一起续费的场景，需要在[DiskChargePrepaid](/document/product/362/15669#DiskChargePrepaid)参数中指定CurInstanceDeadline，此时会按对齐到实例续费后的到期时间来续费询价。
        /// * 支持为多块云盘指定不同的续费时长，此时返回的价格为多块云盘续费的总价格。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceRenewDisksRequest"/></param>
        /// <returns><see cref="InquiryPriceRenewDisksResponse"/></returns>
        public InquiryPriceRenewDisksResponse InquiryPriceRenewDisksSync(InquiryPriceRenewDisksRequest req)
        {
            return InternalRequestAsync<InquiryPriceRenewDisksResponse>(req, "InquiryPriceRenewDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquiryPriceResizeDisk）用于扩容云硬盘询价。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceResizeDiskRequest"/></param>
        /// <returns><see cref="InquiryPriceResizeDiskResponse"/></returns>
        public Task<InquiryPriceResizeDiskResponse> InquiryPriceResizeDisk(InquiryPriceResizeDiskRequest req)
        {
            return InternalRequestAsync<InquiryPriceResizeDiskResponse>(req, "InquiryPriceResizeDisk");
        }

        /// <summary>
        /// 本接口（InquiryPriceResizeDisk）用于扩容云硬盘询价。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceResizeDiskRequest"/></param>
        /// <returns><see cref="InquiryPriceResizeDiskResponse"/></returns>
        public InquiryPriceResizeDiskResponse InquiryPriceResizeDiskSync(InquiryPriceResizeDiskRequest req)
        {
            return InternalRequestAsync<InquiryPriceResizeDiskResponse>(req, "InquiryPriceResizeDisk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyAutoSnapshotPolicyAttribute）用于修改定期快照策略属性。
        /// 
        /// * 可通过该接口修改定期快照策略的执行策略、名称、是否激活等属性。
        /// * 修改保留天数时必须保证不与是否永久保留属性冲突，否则整个操作失败，以特定的错误码返回。
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoSnapshotPolicyAttributeRequest"/></param>
        /// <returns><see cref="ModifyAutoSnapshotPolicyAttributeResponse"/></returns>
        public Task<ModifyAutoSnapshotPolicyAttributeResponse> ModifyAutoSnapshotPolicyAttribute(ModifyAutoSnapshotPolicyAttributeRequest req)
        {
            return InternalRequestAsync<ModifyAutoSnapshotPolicyAttributeResponse>(req, "ModifyAutoSnapshotPolicyAttribute");
        }

        /// <summary>
        /// 本接口（ModifyAutoSnapshotPolicyAttribute）用于修改定期快照策略属性。
        /// 
        /// * 可通过该接口修改定期快照策略的执行策略、名称、是否激活等属性。
        /// * 修改保留天数时必须保证不与是否永久保留属性冲突，否则整个操作失败，以特定的错误码返回。
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoSnapshotPolicyAttributeRequest"/></param>
        /// <returns><see cref="ModifyAutoSnapshotPolicyAttributeResponse"/></returns>
        public ModifyAutoSnapshotPolicyAttributeResponse ModifyAutoSnapshotPolicyAttributeSync(ModifyAutoSnapshotPolicyAttributeRequest req)
        {
            return InternalRequestAsync<ModifyAutoSnapshotPolicyAttributeResponse>(req, "ModifyAutoSnapshotPolicyAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// * 只支持修改弹性云盘的项目ID。随云主机创建的云硬盘项目ID与云主机联动。是否是弹性云盘可以通过[DescribeDisks](/document/product/362/16315)接口查询，见输出参数中Portable字段解释。
        /// * “云硬盘名称”仅为方便用户自己管理之用，腾讯云并不以此名称作为提交工单或是进行云盘管理操作的依据。
        /// * 支持批量操作，如果传入多个云盘ID，则所有云盘修改为同一属性。如果存在不允许操作的云盘，则操作不执行，以特定错误码返回。
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskAttributesRequest"/></param>
        /// <returns><see cref="ModifyDiskAttributesResponse"/></returns>
        public Task<ModifyDiskAttributesResponse> ModifyDiskAttributes(ModifyDiskAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDiskAttributesResponse>(req, "ModifyDiskAttributes");
        }

        /// <summary>
        /// * 只支持修改弹性云盘的项目ID。随云主机创建的云硬盘项目ID与云主机联动。是否是弹性云盘可以通过[DescribeDisks](/document/product/362/16315)接口查询，见输出参数中Portable字段解释。
        /// * “云硬盘名称”仅为方便用户自己管理之用，腾讯云并不以此名称作为提交工单或是进行云盘管理操作的依据。
        /// * 支持批量操作，如果传入多个云盘ID，则所有云盘修改为同一属性。如果存在不允许操作的云盘，则操作不执行，以特定错误码返回。
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskAttributesRequest"/></param>
        /// <returns><see cref="ModifyDiskAttributesResponse"/></returns>
        public ModifyDiskAttributesResponse ModifyDiskAttributesSync(ModifyDiskAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDiskAttributesResponse>(req, "ModifyDiskAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口 (ModifyDiskBackupQuota) 用于修改云硬盘备份点配额。
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskBackupQuotaRequest"/></param>
        /// <returns><see cref="ModifyDiskBackupQuotaResponse"/></returns>
        public Task<ModifyDiskBackupQuotaResponse> ModifyDiskBackupQuota(ModifyDiskBackupQuotaRequest req)
        {
            return InternalRequestAsync<ModifyDiskBackupQuotaResponse>(req, "ModifyDiskBackupQuota");
        }

        /// <summary>
        /// 此接口 (ModifyDiskBackupQuota) 用于修改云硬盘备份点配额。
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskBackupQuotaRequest"/></param>
        /// <returns><see cref="ModifyDiskBackupQuotaResponse"/></returns>
        public ModifyDiskBackupQuotaResponse ModifyDiskBackupQuotaSync(ModifyDiskBackupQuotaRequest req)
        {
            return InternalRequestAsync<ModifyDiskBackupQuotaResponse>(req, "ModifyDiskBackupQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDiskExtraPerformance）用于调整云硬盘额外的性能。
        /// 
        /// * 目前仅支持增强型SSD云硬盘(CLOUD_HSSD)和极速型SSD云硬盘（CLOUD_TSSD）。
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskExtraPerformanceRequest"/></param>
        /// <returns><see cref="ModifyDiskExtraPerformanceResponse"/></returns>
        public Task<ModifyDiskExtraPerformanceResponse> ModifyDiskExtraPerformance(ModifyDiskExtraPerformanceRequest req)
        {
            return InternalRequestAsync<ModifyDiskExtraPerformanceResponse>(req, "ModifyDiskExtraPerformance");
        }

        /// <summary>
        /// 本接口（ModifyDiskExtraPerformance）用于调整云硬盘额外的性能。
        /// 
        /// * 目前仅支持增强型SSD云硬盘(CLOUD_HSSD)和极速型SSD云硬盘（CLOUD_TSSD）。
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskExtraPerformanceRequest"/></param>
        /// <returns><see cref="ModifyDiskExtraPerformanceResponse"/></returns>
        public ModifyDiskExtraPerformanceResponse ModifyDiskExtraPerformanceSync(ModifyDiskExtraPerformanceRequest req)
        {
            return InternalRequestAsync<ModifyDiskExtraPerformanceResponse>(req, "ModifyDiskExtraPerformance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ModifyDiskSecurityConfigurations)用于修改云硬盘安全配置
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskSecurityConfigurationsRequest"/></param>
        /// <returns><see cref="ModifyDiskSecurityConfigurationsResponse"/></returns>
        public Task<ModifyDiskSecurityConfigurationsResponse> ModifyDiskSecurityConfigurations(ModifyDiskSecurityConfigurationsRequest req)
        {
            return InternalRequestAsync<ModifyDiskSecurityConfigurationsResponse>(req, "ModifyDiskSecurityConfigurations");
        }

        /// <summary>
        /// 本接口(ModifyDiskSecurityConfigurations)用于修改云硬盘安全配置
        /// </summary>
        /// <param name="req"><see cref="ModifyDiskSecurityConfigurationsRequest"/></param>
        /// <returns><see cref="ModifyDiskSecurityConfigurationsResponse"/></returns>
        public ModifyDiskSecurityConfigurationsResponse ModifyDiskSecurityConfigurationsSync(ModifyDiskSecurityConfigurationsRequest req)
        {
            return InternalRequestAsync<ModifyDiskSecurityConfigurationsResponse>(req, "ModifyDiskSecurityConfigurations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (ModifyDisksChargeType) 用于切换云硬盘的计费模式。
        /// 
        /// 非弹性云硬盘不支持此接口，请通过修改实例计费模式接口将实例连同非弹性云硬盘一起转换。
        /// </summary>
        /// <param name="req"><see cref="ModifyDisksChargeTypeRequest"/></param>
        /// <returns><see cref="ModifyDisksChargeTypeResponse"/></returns>
        public Task<ModifyDisksChargeTypeResponse> ModifyDisksChargeType(ModifyDisksChargeTypeRequest req)
        {
            return InternalRequestAsync<ModifyDisksChargeTypeResponse>(req, "ModifyDisksChargeType");
        }

        /// <summary>
        /// 本接口 (ModifyDisksChargeType) 用于切换云硬盘的计费模式。
        /// 
        /// 非弹性云硬盘不支持此接口，请通过修改实例计费模式接口将实例连同非弹性云硬盘一起转换。
        /// </summary>
        /// <param name="req"><see cref="ModifyDisksChargeTypeRequest"/></param>
        /// <returns><see cref="ModifyDisksChargeTypeResponse"/></returns>
        public ModifyDisksChargeTypeResponse ModifyDisksChargeTypeSync(ModifyDisksChargeTypeRequest req)
        {
            return InternalRequestAsync<ModifyDisksChargeTypeResponse>(req, "ModifyDisksChargeType")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDisksRenewFlag）用于修改云硬盘续费标识，支持批量修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyDisksRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyDisksRenewFlagResponse"/></returns>
        public Task<ModifyDisksRenewFlagResponse> ModifyDisksRenewFlag(ModifyDisksRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyDisksRenewFlagResponse>(req, "ModifyDisksRenewFlag");
        }

        /// <summary>
        /// 本接口（ModifyDisksRenewFlag）用于修改云硬盘续费标识，支持批量修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyDisksRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyDisksRenewFlagResponse"/></returns>
        public ModifyDisksRenewFlagResponse ModifyDisksRenewFlagSync(ModifyDisksRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyDisksRenewFlagResponse>(req, "ModifyDisksRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改单副本SSD硬盘的属性，包括硬盘名称和项目ID。
        /// </summary>
        /// <param name="req"><see cref="ModifyRemoteDiskAttributesRequest"/></param>
        /// <returns><see cref="ModifyRemoteDiskAttributesResponse"/></returns>
        public Task<ModifyRemoteDiskAttributesResponse> ModifyRemoteDiskAttributes(ModifyRemoteDiskAttributesRequest req)
        {
            return InternalRequestAsync<ModifyRemoteDiskAttributesResponse>(req, "ModifyRemoteDiskAttributes");
        }

        /// <summary>
        /// 本接口用于修改单副本SSD硬盘的属性，包括硬盘名称和项目ID。
        /// </summary>
        /// <param name="req"><see cref="ModifyRemoteDiskAttributesRequest"/></param>
        /// <returns><see cref="ModifyRemoteDiskAttributesResponse"/></returns>
        public ModifyRemoteDiskAttributesResponse ModifyRemoteDiskAttributesSync(ModifyRemoteDiskAttributesRequest req)
        {
            return InternalRequestAsync<ModifyRemoteDiskAttributesResponse>(req, "ModifyRemoteDiskAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifySnapshotAttribute）用于修改指定快照的属性。
        /// 
        /// * 本接口支持修改快照名称及到期时间，以及将非永久快照修改为永久快照。
        /// * “快照名称”仅为方便用户管理之用，腾讯云并不以此名称作为提交工单或是进行快照管理操作的依据。
        /// </summary>
        /// <param name="req"><see cref="ModifySnapshotAttributeRequest"/></param>
        /// <returns><see cref="ModifySnapshotAttributeResponse"/></returns>
        public Task<ModifySnapshotAttributeResponse> ModifySnapshotAttribute(ModifySnapshotAttributeRequest req)
        {
            return InternalRequestAsync<ModifySnapshotAttributeResponse>(req, "ModifySnapshotAttribute");
        }

        /// <summary>
        /// 本接口（ModifySnapshotAttribute）用于修改指定快照的属性。
        /// 
        /// * 本接口支持修改快照名称及到期时间，以及将非永久快照修改为永久快照。
        /// * “快照名称”仅为方便用户管理之用，腾讯云并不以此名称作为提交工单或是进行快照管理操作的依据。
        /// </summary>
        /// <param name="req"><see cref="ModifySnapshotAttributeRequest"/></param>
        /// <returns><see cref="ModifySnapshotAttributeResponse"/></returns>
        public ModifySnapshotAttributeResponse ModifySnapshotAttributeSync(ModifySnapshotAttributeRequest req)
        {
            return InternalRequestAsync<ModifySnapshotAttributeResponse>(req, "ModifySnapshotAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifySnapshotsSharePermission）用于修改快照分享信息。
        /// 
        /// 分享快照后，被分享账户可以通过该快照创建云硬盘。
        /// * 每个快照最多可分享给50个账户。
        /// * 分享快照无法更改名称，描述，仅可用于创建云硬盘。
        /// * 只支持分享到对方账户相同地域。
        /// * 仅支持分享数据盘快照。
        /// </summary>
        /// <param name="req"><see cref="ModifySnapshotsSharePermissionRequest"/></param>
        /// <returns><see cref="ModifySnapshotsSharePermissionResponse"/></returns>
        public Task<ModifySnapshotsSharePermissionResponse> ModifySnapshotsSharePermission(ModifySnapshotsSharePermissionRequest req)
        {
            return InternalRequestAsync<ModifySnapshotsSharePermissionResponse>(req, "ModifySnapshotsSharePermission");
        }

        /// <summary>
        /// 本接口（ModifySnapshotsSharePermission）用于修改快照分享信息。
        /// 
        /// 分享快照后，被分享账户可以通过该快照创建云硬盘。
        /// * 每个快照最多可分享给50个账户。
        /// * 分享快照无法更改名称，描述，仅可用于创建云硬盘。
        /// * 只支持分享到对方账户相同地域。
        /// * 仅支持分享数据盘快照。
        /// </summary>
        /// <param name="req"><see cref="ModifySnapshotsSharePermissionRequest"/></param>
        /// <returns><see cref="ModifySnapshotsSharePermissionResponse"/></returns>
        public ModifySnapshotsSharePermissionResponse ModifySnapshotsSharePermissionSync(ModifySnapshotsSharePermissionRequest req)
        {
            return InternalRequestAsync<ModifySnapshotsSharePermissionResponse>(req, "ModifySnapshotsSharePermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RenewDisk）用于续费云硬盘。
        /// 
        /// * 只支持预付费的云硬盘。云硬盘类型可以通过[DescribeDisks](/document/product/362/16315)接口查询，见输出参数中DiskChargeType字段解释。
        /// * 支持与挂载实例一起续费的场景，需要在[DiskChargePrepaid](/document/product/362/15669#DiskChargePrepaid)参数中指定CurInstanceDeadline，此时会按对齐到子机续费后的到期时间来续费。
        /// </summary>
        /// <param name="req"><see cref="RenewDiskRequest"/></param>
        /// <returns><see cref="RenewDiskResponse"/></returns>
        public Task<RenewDiskResponse> RenewDisk(RenewDiskRequest req)
        {
            return InternalRequestAsync<RenewDiskResponse>(req, "RenewDisk");
        }

        /// <summary>
        /// 本接口（RenewDisk）用于续费云硬盘。
        /// 
        /// * 只支持预付费的云硬盘。云硬盘类型可以通过[DescribeDisks](/document/product/362/16315)接口查询，见输出参数中DiskChargeType字段解释。
        /// * 支持与挂载实例一起续费的场景，需要在[DiskChargePrepaid](/document/product/362/15669#DiskChargePrepaid)参数中指定CurInstanceDeadline，此时会按对齐到子机续费后的到期时间来续费。
        /// </summary>
        /// <param name="req"><see cref="RenewDiskRequest"/></param>
        /// <returns><see cref="RenewDiskResponse"/></returns>
        public RenewDiskResponse RenewDiskSync(RenewDiskRequest req)
        {
            return InternalRequestAsync<RenewDiskResponse>(req, "RenewDisk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于续费弹性单副本SSD硬盘。用户发起续费下单后，由计费系统完成扣费和到期时间更新。
        /// </summary>
        /// <param name="req"><see cref="RenewRemoteDiskRequest"/></param>
        /// <returns><see cref="RenewRemoteDiskResponse"/></returns>
        public Task<RenewRemoteDiskResponse> RenewRemoteDisk(RenewRemoteDiskRequest req)
        {
            return InternalRequestAsync<RenewRemoteDiskResponse>(req, "RenewRemoteDisk");
        }

        /// <summary>
        /// 该接口用于续费弹性单副本SSD硬盘。用户发起续费下单后，由计费系统完成扣费和到期时间更新。
        /// </summary>
        /// <param name="req"><see cref="RenewRemoteDiskRequest"/></param>
        /// <returns><see cref="RenewRemoteDiskResponse"/></returns>
        public RenewRemoteDiskResponse RenewRemoteDiskSync(RenewRemoteDiskRequest req)
        {
            return InternalRequestAsync<RenewRemoteDiskResponse>(req, "RenewRemoteDisk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ResizeDisk）用于扩容云硬盘。
        /// 
        /// * 只支持扩容弹性云盘。云硬盘类型可以通过[DescribeDisks](/document/product/362/16315)接口查询，见输出参数中Portable字段解释。非弹性云硬盘需通过[ResizeInstanceDisks](/document/product/213/15731)接口扩容。
        /// * 本接口为异步接口，接口成功返回时，云盘并未立即扩容到指定大小，可通过接口[DescribeDisks](/document/product/362/16315)来查询对应云盘的状态，如果云盘的状态为“EXPANDING”，表示正在扩容中。
        /// </summary>
        /// <param name="req"><see cref="ResizeDiskRequest"/></param>
        /// <returns><see cref="ResizeDiskResponse"/></returns>
        public Task<ResizeDiskResponse> ResizeDisk(ResizeDiskRequest req)
        {
            return InternalRequestAsync<ResizeDiskResponse>(req, "ResizeDisk");
        }

        /// <summary>
        /// 本接口（ResizeDisk）用于扩容云硬盘。
        /// 
        /// * 只支持扩容弹性云盘。云硬盘类型可以通过[DescribeDisks](/document/product/362/16315)接口查询，见输出参数中Portable字段解释。非弹性云硬盘需通过[ResizeInstanceDisks](/document/product/213/15731)接口扩容。
        /// * 本接口为异步接口，接口成功返回时，云盘并未立即扩容到指定大小，可通过接口[DescribeDisks](/document/product/362/16315)来查询对应云盘的状态，如果云盘的状态为“EXPANDING”，表示正在扩容中。
        /// </summary>
        /// <param name="req"><see cref="ResizeDiskRequest"/></param>
        /// <returns><see cref="ResizeDiskResponse"/></returns>
        public ResizeDiskResponse ResizeDiskSync(ResizeDiskRequest req)
        {
            return InternalRequestAsync<ResizeDiskResponse>(req, "ResizeDisk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于获取创建弹性单副本SSD硬盘的订单参数，生成的订单参数由前端透传到计费系统用于发货。创建时必须指定云服务器实例。
        /// </summary>
        /// <param name="req"><see cref="SwitchParameterCreateRemoteDisksRequest"/></param>
        /// <returns><see cref="SwitchParameterCreateRemoteDisksResponse"/></returns>
        public Task<SwitchParameterCreateRemoteDisksResponse> SwitchParameterCreateRemoteDisks(SwitchParameterCreateRemoteDisksRequest req)
        {
            return InternalRequestAsync<SwitchParameterCreateRemoteDisksResponse>(req, "SwitchParameterCreateRemoteDisks");
        }

        /// <summary>
        /// 该接口用于获取创建弹性单副本SSD硬盘的订单参数，生成的订单参数由前端透传到计费系统用于发货。创建时必须指定云服务器实例。
        /// </summary>
        /// <param name="req"><see cref="SwitchParameterCreateRemoteDisksRequest"/></param>
        /// <returns><see cref="SwitchParameterCreateRemoteDisksResponse"/></returns>
        public SwitchParameterCreateRemoteDisksResponse SwitchParameterCreateRemoteDisksSync(SwitchParameterCreateRemoteDisksRequest req)
        {
            return InternalRequestAsync<SwitchParameterCreateRemoteDisksResponse>(req, "SwitchParameterCreateRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于获取续费弹性单副本SSD硬盘的订单参数，生成的订单参数由前端透传到计费系统用于续费。
        /// </summary>
        /// <param name="req"><see cref="SwitchParameterRenewRemoteDisksRequest"/></param>
        /// <returns><see cref="SwitchParameterRenewRemoteDisksResponse"/></returns>
        public Task<SwitchParameterRenewRemoteDisksResponse> SwitchParameterRenewRemoteDisks(SwitchParameterRenewRemoteDisksRequest req)
        {
            return InternalRequestAsync<SwitchParameterRenewRemoteDisksResponse>(req, "SwitchParameterRenewRemoteDisks");
        }

        /// <summary>
        /// 该接口用于获取续费弹性单副本SSD硬盘的订单参数，生成的订单参数由前端透传到计费系统用于续费。
        /// </summary>
        /// <param name="req"><see cref="SwitchParameterRenewRemoteDisksRequest"/></param>
        /// <returns><see cref="SwitchParameterRenewRemoteDisksResponse"/></returns>
        public SwitchParameterRenewRemoteDisksResponse SwitchParameterRenewRemoteDisksSync(SwitchParameterRenewRemoteDisksRequest req)
        {
            return InternalRequestAsync<SwitchParameterRenewRemoteDisksResponse>(req, "SwitchParameterRenewRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（TerminateDisks）用于退还云硬盘。
        /// 
        /// * 不再使用的云盘，可通过本接口主动退还。
        /// * 本接口支持退还预付费云盘和按小时后付费云盘。按小时后付费云盘可直接退还，预付费云盘需符合退还规则。
        /// * 支持批量操作，每次请求批量云硬盘的上限为100。如果批量云盘存在不允许操作的，请求会以特定错误码返回。
        /// </summary>
        /// <param name="req"><see cref="TerminateDisksRequest"/></param>
        /// <returns><see cref="TerminateDisksResponse"/></returns>
        public Task<TerminateDisksResponse> TerminateDisks(TerminateDisksRequest req)
        {
            return InternalRequestAsync<TerminateDisksResponse>(req, "TerminateDisks");
        }

        /// <summary>
        /// 本接口（TerminateDisks）用于退还云硬盘。
        /// 
        /// * 不再使用的云盘，可通过本接口主动退还。
        /// * 本接口支持退还预付费云盘和按小时后付费云盘。按小时后付费云盘可直接退还，预付费云盘需符合退还规则。
        /// * 支持批量操作，每次请求批量云硬盘的上限为100。如果批量云盘存在不允许操作的，请求会以特定错误码返回。
        /// </summary>
        /// <param name="req"><see cref="TerminateDisksRequest"/></param>
        /// <returns><see cref="TerminateDisksResponse"/></returns>
        public TerminateDisksResponse TerminateDisksSync(TerminateDisksRequest req)
        {
            return InternalRequestAsync<TerminateDisksResponse>(req, "TerminateDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于销毁一个或多个弹性单副本SSD硬盘。仅支持弹性盘类型，且要求硬盘处于 INITED 或 UNINIT 状态。
        /// </summary>
        /// <param name="req"><see cref="TerminateRemoteDisksRequest"/></param>
        /// <returns><see cref="TerminateRemoteDisksResponse"/></returns>
        public Task<TerminateRemoteDisksResponse> TerminateRemoteDisks(TerminateRemoteDisksRequest req)
        {
            return InternalRequestAsync<TerminateRemoteDisksResponse>(req, "TerminateRemoteDisks");
        }

        /// <summary>
        /// 本接口用于销毁一个或多个弹性单副本SSD硬盘。仅支持弹性盘类型，且要求硬盘处于 INITED 或 UNINIT 状态。
        /// </summary>
        /// <param name="req"><see cref="TerminateRemoteDisksRequest"/></param>
        /// <returns><see cref="TerminateRemoteDisksResponse"/></returns>
        public TerminateRemoteDisksResponse TerminateRemoteDisksSync(TerminateRemoteDisksRequest req)
        {
            return InternalRequestAsync<TerminateRemoteDisksResponse>(req, "TerminateRemoteDisks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UnbindAutoSnapshotPolicy）用于解除云硬盘绑定的定期快照策略。
        /// 
        /// * 支持批量操作，可一次解除多个云盘与同一定期快照策略的绑定。 
        /// * 如果传入的云盘未绑定到当前定期快照策略，接口将自动跳过，仅解绑与当前定期快照策略绑定的云盘。
        /// </summary>
        /// <param name="req"><see cref="UnbindAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="UnbindAutoSnapshotPolicyResponse"/></returns>
        public Task<UnbindAutoSnapshotPolicyResponse> UnbindAutoSnapshotPolicy(UnbindAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<UnbindAutoSnapshotPolicyResponse>(req, "UnbindAutoSnapshotPolicy");
        }

        /// <summary>
        /// 本接口（UnbindAutoSnapshotPolicy）用于解除云硬盘绑定的定期快照策略。
        /// 
        /// * 支持批量操作，可一次解除多个云盘与同一定期快照策略的绑定。 
        /// * 如果传入的云盘未绑定到当前定期快照策略，接口将自动跳过，仅解绑与当前定期快照策略绑定的云盘。
        /// </summary>
        /// <param name="req"><see cref="UnbindAutoSnapshotPolicyRequest"/></param>
        /// <returns><see cref="UnbindAutoSnapshotPolicyResponse"/></returns>
        public UnbindAutoSnapshotPolicyResponse UnbindAutoSnapshotPolicySync(UnbindAutoSnapshotPolicyRequest req)
        {
            return InternalRequestAsync<UnbindAutoSnapshotPolicyResponse>(req, "UnbindAutoSnapshotPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
