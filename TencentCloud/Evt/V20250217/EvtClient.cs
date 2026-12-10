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

namespace TencentCloud.Evt.V20250217
{

   using System.Threading.Tasks;
   using TencentCloud.Evt.V20250217.Models;

   public class EvtClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "evt.tencentcloudapi.com";
       private const string version = "2025-02-17";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public EvtClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public EvtClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 执行审批
        /// </summary>
        /// <param name="req"><see cref="CompleteApprovalRequest"/></param>
        /// <returns><see cref="CompleteApprovalResponse"/></returns>
        public Task<CompleteApprovalResponse> CompleteApproval(CompleteApprovalRequest req)
        {
            return InternalRequestAsync<CompleteApprovalResponse>(req, "CompleteApproval");
        }

        /// <summary>
        /// 执行审批
        /// </summary>
        /// <param name="req"><see cref="CompleteApprovalRequest"/></param>
        /// <returns><see cref="CompleteApprovalResponse"/></returns>
        public CompleteApprovalResponse CompleteApprovalSync(CompleteApprovalRequest req)
        {
            return InternalRequestAsync<CompleteApprovalResponse>(req, "CompleteApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建人员
        /// </summary>
        /// <param name="req"><see cref="CreateRoleUserRequest"/></param>
        /// <returns><see cref="CreateRoleUserResponse"/></returns>
        public Task<CreateRoleUserResponse> CreateRoleUser(CreateRoleUserRequest req)
        {
            return InternalRequestAsync<CreateRoleUserResponse>(req, "CreateRoleUser");
        }

        /// <summary>
        /// 创建人员
        /// </summary>
        /// <param name="req"><see cref="CreateRoleUserRequest"/></param>
        /// <returns><see cref="CreateRoleUserResponse"/></returns>
        public CreateRoleUserResponse CreateRoleUserSync(CreateRoleUserRequest req)
        {
            return InternalRequestAsync<CreateRoleUserResponse>(req, "CreateRoleUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除自定义用户
        /// </summary>
        /// <param name="req"><see cref="DeleteRoleUserRequest"/></param>
        /// <returns><see cref="DeleteRoleUserResponse"/></returns>
        public Task<DeleteRoleUserResponse> DeleteRoleUser(DeleteRoleUserRequest req)
        {
            return InternalRequestAsync<DeleteRoleUserResponse>(req, "DeleteRoleUser");
        }

        /// <summary>
        /// 删除自定义用户
        /// </summary>
        /// <param name="req"><see cref="DeleteRoleUserRequest"/></param>
        /// <returns><see cref="DeleteRoleUserResponse"/></returns>
        public DeleteRoleUserResponse DeleteRoleUserSync(DeleteRoleUserRequest req)
        {
            return InternalRequestAsync<DeleteRoleUserResponse>(req, "DeleteRoleUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 推送事件数据
        /// </summary>
        /// <param name="req"><see cref="PutEventRequest"/></param>
        /// <returns><see cref="PutEventResponse"/></returns>
        public Task<PutEventResponse> PutEvent(PutEventRequest req)
        {
            return InternalRequestAsync<PutEventResponse>(req, "PutEvent");
        }

        /// <summary>
        /// 推送事件数据
        /// </summary>
        /// <param name="req"><see cref="PutEventRequest"/></param>
        /// <returns><see cref="PutEventResponse"/></returns>
        public PutEventResponse PutEventSync(PutEventRequest req)
        {
            return InternalRequestAsync<PutEventResponse>(req, "PutEvent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 推送事件数据
        /// </summary>
        /// <param name="req"><see cref="PutMessageRequest"/></param>
        /// <returns><see cref="PutMessageResponse"/></returns>
        public Task<PutMessageResponse> PutMessage(PutMessageRequest req)
        {
            return InternalRequestAsync<PutMessageResponse>(req, "PutMessage");
        }

        /// <summary>
        /// 推送事件数据
        /// </summary>
        /// <param name="req"><see cref="PutMessageRequest"/></param>
        /// <returns><see cref="PutMessageResponse"/></returns>
        public PutMessageResponse PutMessageSync(PutMessageRequest req)
        {
            return InternalRequestAsync<PutMessageResponse>(req, "PutMessage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
