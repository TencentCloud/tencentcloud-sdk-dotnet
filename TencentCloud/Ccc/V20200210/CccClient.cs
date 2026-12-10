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

namespace TencentCloud.Ccc.V20200210
{

   using System.Threading.Tasks;
   using TencentCloud.Ccc.V20200210.Models;

   public class CccClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "ccc.tencentcloudapi.com";
       private const string version = "2020-02-10";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public CccClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public CccClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 停止座席巡航式外呼任务
        /// </summary>
        /// <param name="req"><see cref="AbortAgentCruiseDialingCampaignRequest"/></param>
        /// <returns><see cref="AbortAgentCruiseDialingCampaignResponse"/></returns>
        public Task<AbortAgentCruiseDialingCampaignResponse> AbortAgentCruiseDialingCampaign(AbortAgentCruiseDialingCampaignRequest req)
        {
            return InternalRequestAsync<AbortAgentCruiseDialingCampaignResponse>(req, "AbortAgentCruiseDialingCampaign");
        }

        /// <summary>
        /// 停止座席巡航式外呼任务
        /// </summary>
        /// <param name="req"><see cref="AbortAgentCruiseDialingCampaignRequest"/></param>
        /// <returns><see cref="AbortAgentCruiseDialingCampaignResponse"/></returns>
        public AbortAgentCruiseDialingCampaignResponse AbortAgentCruiseDialingCampaignSync(AbortAgentCruiseDialingCampaignRequest req)
        {
            return InternalRequestAsync<AbortAgentCruiseDialingCampaignResponse>(req, "AbortAgentCruiseDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="AbortPredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="AbortPredictiveDialingCampaignResponse"/></returns>
        public Task<AbortPredictiveDialingCampaignResponse> AbortPredictiveDialingCampaign(AbortPredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<AbortPredictiveDialingCampaignResponse>(req, "AbortPredictiveDialingCampaign");
        }

        /// <summary>
        /// 停止预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="AbortPredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="AbortPredictiveDialingCampaignResponse"/></returns>
        public AbortPredictiveDialingCampaignResponse AbortPredictiveDialingCampaignSync(AbortPredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<AbortPredictiveDialingCampaignResponse>(req, "AbortPredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定号码呼入回调接口
        /// </summary>
        /// <param name="req"><see cref="BindNumberCallInInterfaceRequest"/></param>
        /// <returns><see cref="BindNumberCallInInterfaceResponse"/></returns>
        public Task<BindNumberCallInInterfaceResponse> BindNumberCallInInterface(BindNumberCallInInterfaceRequest req)
        {
            return InternalRequestAsync<BindNumberCallInInterfaceResponse>(req, "BindNumberCallInInterface");
        }

        /// <summary>
        /// 绑定号码呼入回调接口
        /// </summary>
        /// <param name="req"><see cref="BindNumberCallInInterfaceRequest"/></param>
        /// <returns><see cref="BindNumberCallInInterfaceResponse"/></returns>
        public BindNumberCallInInterfaceResponse BindNumberCallInInterfaceSync(BindNumberCallInInterfaceRequest req)
        {
            return InternalRequestAsync<BindNumberCallInInterfaceResponse>(req, "BindNumberCallInInterface")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定号码外呼技能组
        /// </summary>
        /// <param name="req"><see cref="BindNumberCallOutSkillGroupRequest"/></param>
        /// <returns><see cref="BindNumberCallOutSkillGroupResponse"/></returns>
        public Task<BindNumberCallOutSkillGroupResponse> BindNumberCallOutSkillGroup(BindNumberCallOutSkillGroupRequest req)
        {
            return InternalRequestAsync<BindNumberCallOutSkillGroupResponse>(req, "BindNumberCallOutSkillGroup");
        }

        /// <summary>
        /// 绑定号码外呼技能组
        /// </summary>
        /// <param name="req"><see cref="BindNumberCallOutSkillGroupRequest"/></param>
        /// <returns><see cref="BindNumberCallOutSkillGroupResponse"/></returns>
        public BindNumberCallOutSkillGroupResponse BindNumberCallOutSkillGroupSync(BindNumberCallOutSkillGroupRequest req)
        {
            return InternalRequestAsync<BindNumberCallOutSkillGroupResponse>(req, "BindNumberCallOutSkillGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定座席所属技能组
        /// </summary>
        /// <param name="req"><see cref="BindStaffSkillGroupListRequest"/></param>
        /// <returns><see cref="BindStaffSkillGroupListResponse"/></returns>
        public Task<BindStaffSkillGroupListResponse> BindStaffSkillGroupList(BindStaffSkillGroupListRequest req)
        {
            return InternalRequestAsync<BindStaffSkillGroupListResponse>(req, "BindStaffSkillGroupList");
        }

        /// <summary>
        /// 绑定座席所属技能组
        /// </summary>
        /// <param name="req"><see cref="BindStaffSkillGroupListRequest"/></param>
        /// <returns><see cref="BindStaffSkillGroupListResponse"/></returns>
        public BindStaffSkillGroupListResponse BindStaffSkillGroupListSync(BindStaffSkillGroupListRequest req)
        {
            return InternalRequestAsync<BindStaffSkillGroupListResponse>(req, "BindStaffSkillGroupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 提供服务端控制机器人的功能
        /// </summary>
        /// <param name="req"><see cref="ControlAIConversationRequest"/></param>
        /// <returns><see cref="ControlAIConversationResponse"/></returns>
        public Task<ControlAIConversationResponse> ControlAIConversation(ControlAIConversationRequest req)
        {
            return InternalRequestAsync<ControlAIConversationResponse>(req, "ControlAIConversation");
        }

        /// <summary>
        /// 提供服务端控制机器人的功能
        /// </summary>
        /// <param name="req"><see cref="ControlAIConversationRequest"/></param>
        /// <returns><see cref="ControlAIConversationResponse"/></returns>
        public ControlAIConversationResponse ControlAIConversationSync(ControlAIConversationRequest req)
        {
            return InternalRequestAsync<ControlAIConversationResponse>(req, "ControlAIConversation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建**一次性的智能体外呼通话**。你可以在管理端-智能体管理中，新建语音智能体，进行 [对话流程配置](https://cloud.tencent.com/document/product/679/119796) 。该接口可调用配置完成的智能体发起单次的外呼任务。若需创建批量智能体外呼任务，请参考文档 [创建自动外呼任务](https://cloud.tencent.com/document/product/679/69194)。
        /// 
        /// 该功能需购买语音智能体通话套餐，并且仅限自有电话号码使用。详情请参考 [语音智能体通话购买指引](https://cloud.tencent.com/document/product/679/125953)。
        /// </summary>
        /// <param name="req"><see cref="CreateAIAgentCallRequest"/></param>
        /// <returns><see cref="CreateAIAgentCallResponse"/></returns>
        public Task<CreateAIAgentCallResponse> CreateAIAgentCall(CreateAIAgentCallRequest req)
        {
            return InternalRequestAsync<CreateAIAgentCallResponse>(req, "CreateAIAgentCall");
        }

        /// <summary>
        /// 用于创建**一次性的智能体外呼通话**。你可以在管理端-智能体管理中，新建语音智能体，进行 [对话流程配置](https://cloud.tencent.com/document/product/679/119796) 。该接口可调用配置完成的智能体发起单次的外呼任务。若需创建批量智能体外呼任务，请参考文档 [创建自动外呼任务](https://cloud.tencent.com/document/product/679/69194)。
        /// 
        /// 该功能需购买语音智能体通话套餐，并且仅限自有电话号码使用。详情请参考 [语音智能体通话购买指引](https://cloud.tencent.com/document/product/679/125953)。
        /// </summary>
        /// <param name="req"><see cref="CreateAIAgentCallRequest"/></param>
        /// <returns><see cref="CreateAIAgentCallResponse"/></returns>
        public CreateAIAgentCallResponse CreateAIAgentCallSync(CreateAIAgentCallRequest req)
        {
            return InternalRequestAsync<CreateAIAgentCallResponse>(req, "CreateAIAgentCall")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于 **直接调用AI模型** 发起 **单次** 外呼通话，支持通过API参数直接配置模型、提示词、语音等全部通话要素。
        /// 
        /// 该功能需购买语音智能体通话套餐，并且仅限自有电话号码使用。详情请参考 [语音智能体通话购买指引](https://cloud.tencent.com/document/product/679/125953)。
        /// </summary>
        /// <param name="req"><see cref="CreateAICallRequest"/></param>
        /// <returns><see cref="CreateAICallResponse"/></returns>
        public Task<CreateAICallResponse> CreateAICall(CreateAICallRequest req)
        {
            return InternalRequestAsync<CreateAICallResponse>(req, "CreateAICall");
        }

        /// <summary>
        /// 用于 **直接调用AI模型** 发起 **单次** 外呼通话，支持通过API参数直接配置模型、提示词、语音等全部通话要素。
        /// 
        /// 该功能需购买语音智能体通话套餐，并且仅限自有电话号码使用。详情请参考 [语音智能体通话购买指引](https://cloud.tencent.com/document/product/679/125953)。
        /// </summary>
        /// <param name="req"><see cref="CreateAICallRequest"/></param>
        /// <returns><see cref="CreateAICallResponse"/></returns>
        public CreateAICallResponse CreateAICallSync(CreateAICallRequest req)
        {
            return InternalRequestAsync<CreateAICallResponse>(req, "CreateAICall")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建管理端访问链接
        /// </summary>
        /// <param name="req"><see cref="CreateAdminURLRequest"/></param>
        /// <returns><see cref="CreateAdminURLResponse"/></returns>
        public Task<CreateAdminURLResponse> CreateAdminURL(CreateAdminURLRequest req)
        {
            return InternalRequestAsync<CreateAdminURLResponse>(req, "CreateAdminURL");
        }

        /// <summary>
        /// 创建管理端访问链接
        /// </summary>
        /// <param name="req"><see cref="CreateAdminURLRequest"/></param>
        /// <returns><see cref="CreateAdminURLResponse"/></returns>
        public CreateAdminURLResponse CreateAdminURLSync(CreateAdminURLRequest req)
        {
            return InternalRequestAsync<CreateAdminURLResponse>(req, "CreateAdminURL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 座席巡航式外呼。
        /// </summary>
        /// <param name="req"><see cref="CreateAgentCruiseDialingCampaignRequest"/></param>
        /// <returns><see cref="CreateAgentCruiseDialingCampaignResponse"/></returns>
        public Task<CreateAgentCruiseDialingCampaignResponse> CreateAgentCruiseDialingCampaign(CreateAgentCruiseDialingCampaignRequest req)
        {
            return InternalRequestAsync<CreateAgentCruiseDialingCampaignResponse>(req, "CreateAgentCruiseDialingCampaign");
        }

        /// <summary>
        /// 座席巡航式外呼。
        /// </summary>
        /// <param name="req"><see cref="CreateAgentCruiseDialingCampaignRequest"/></param>
        /// <returns><see cref="CreateAgentCruiseDialingCampaignResponse"/></returns>
        public CreateAgentCruiseDialingCampaignResponse CreateAgentCruiseDialingCampaignSync(CreateAgentCruiseDialingCampaignRequest req)
        {
            return InternalRequestAsync<CreateAgentCruiseDialingCampaignResponse>(req, "CreateAgentCruiseDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于**创建批量自动外呼通话**，系统将根据任务配置，自动向指定的**被叫号码列表**发起外呼通话。该接口可调用配置完成的智能体发起批量的外呼任务，你可以在管理端-智能体管理中，新建语音智能体，进行 [对话流程配置](https://cloud.tencent.com/document/product/679/119796)。若需创建单次智能体外呼任务，请参考文档 [创建单次智能体通话](https://cloud.tencent.com/document/product/679/115681)。
        /// 
        /// 该功能需购买语音智能体通话套餐，并且仅限自有电话号码使用。详情请参考 [语音智能体通话购买指引](https://cloud.tencent.com/document/product/679/125953)。
        /// </summary>
        /// <param name="req"><see cref="CreateAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="CreateAutoCalloutTaskResponse"/></returns>
        public Task<CreateAutoCalloutTaskResponse> CreateAutoCalloutTask(CreateAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<CreateAutoCalloutTaskResponse>(req, "CreateAutoCalloutTask");
        }

        /// <summary>
        /// 用于**创建批量自动外呼通话**，系统将根据任务配置，自动向指定的**被叫号码列表**发起外呼通话。该接口可调用配置完成的智能体发起批量的外呼任务，你可以在管理端-智能体管理中，新建语音智能体，进行 [对话流程配置](https://cloud.tencent.com/document/product/679/119796)。若需创建单次智能体外呼任务，请参考文档 [创建单次智能体通话](https://cloud.tencent.com/document/product/679/115681)。
        /// 
        /// 该功能需购买语音智能体通话套餐，并且仅限自有电话号码使用。详情请参考 [语音智能体通话购买指引](https://cloud.tencent.com/document/product/679/125953)。
        /// </summary>
        /// <param name="req"><see cref="CreateAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="CreateAutoCalloutTaskResponse"/></returns>
        public CreateAutoCalloutTaskResponse CreateAutoCalloutTaskSync(CreateAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<CreateAutoCalloutTaskResponse>(req, "CreateAutoCalloutTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建技能组
        /// </summary>
        /// <param name="req"><see cref="CreateCCCSkillGroupRequest"/></param>
        /// <returns><see cref="CreateCCCSkillGroupResponse"/></returns>
        public Task<CreateCCCSkillGroupResponse> CreateCCCSkillGroup(CreateCCCSkillGroupRequest req)
        {
            return InternalRequestAsync<CreateCCCSkillGroupResponse>(req, "CreateCCCSkillGroup");
        }

        /// <summary>
        /// 新建技能组
        /// </summary>
        /// <param name="req"><see cref="CreateCCCSkillGroupRequest"/></param>
        /// <returns><see cref="CreateCCCSkillGroupResponse"/></returns>
        public CreateCCCSkillGroupResponse CreateCCCSkillGroupSync(CreateCCCSkillGroupRequest req)
        {
            return InternalRequestAsync<CreateCCCSkillGroupResponse>(req, "CreateCCCSkillGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建外呼会话，当前仅支持双呼，即先使用平台号码呼出到座席手机上，座席接听后，然后再外呼用户，而且由于运营商频率限制，座席手机号必须先加白名单，避免频控导致外呼失败。所以调用此接口前，下述操作均已完成
        /// 1. UserId 指定的座席已经[绑定手机号](https://cloud.tencent.com/document/product/679/76067#.E6.AD.A5.E9.AA.A42.EF.BC.9A.E5.AE.8C.E5.96.84.E8.B4.A6.E5.8F.B7.E4.BF.A1.E6.81.AF)
        /// 2. 座席绑定的手机号已经[申请并通过了外呼白名单](https://cloud.tencent.com/document/product/679/76744#.E6.93.8D.E4.BD.9C.E6.AD.A5.E9.AA.A4)
        /// 3. 当前座席侧只能呼叫其手机，所以 IsForceMobile 字段当前必须为 true
        /// 4. 被叫不要填当前 UserId 所绑定的手机号，否则会造成占线呼叫失败
        /// </summary>
        /// <param name="req"><see cref="CreateCallOutSessionRequest"/></param>
        /// <returns><see cref="CreateCallOutSessionResponse"/></returns>
        public Task<CreateCallOutSessionResponse> CreateCallOutSession(CreateCallOutSessionRequest req)
        {
            return InternalRequestAsync<CreateCallOutSessionResponse>(req, "CreateCallOutSession");
        }

        /// <summary>
        /// 创建外呼会话，当前仅支持双呼，即先使用平台号码呼出到座席手机上，座席接听后，然后再外呼用户，而且由于运营商频率限制，座席手机号必须先加白名单，避免频控导致外呼失败。所以调用此接口前，下述操作均已完成
        /// 1. UserId 指定的座席已经[绑定手机号](https://cloud.tencent.com/document/product/679/76067#.E6.AD.A5.E9.AA.A42.EF.BC.9A.E5.AE.8C.E5.96.84.E8.B4.A6.E5.8F.B7.E4.BF.A1.E6.81.AF)
        /// 2. 座席绑定的手机号已经[申请并通过了外呼白名单](https://cloud.tencent.com/document/product/679/76744#.E6.93.8D.E4.BD.9C.E6.AD.A5.E9.AA.A4)
        /// 3. 当前座席侧只能呼叫其手机，所以 IsForceMobile 字段当前必须为 true
        /// 4. 被叫不要填当前 UserId 所绑定的手机号，否则会造成占线呼叫失败
        /// </summary>
        /// <param name="req"><see cref="CreateCallOutSessionRequest"/></param>
        /// <returns><see cref="CreateCallOutSessionResponse"/></returns>
        public CreateCallOutSessionResponse CreateCallOutSessionSync(CreateCallOutSessionRequest req)
        {
            return InternalRequestAsync<CreateCallOutSessionResponse>(req, "CreateCallOutSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于无限频率地呼叫坐席手机
        /// </summary>
        /// <param name="req"><see cref="CreateCarrierPrivilegeNumberApplicantRequest"/></param>
        /// <returns><see cref="CreateCarrierPrivilegeNumberApplicantResponse"/></returns>
        public Task<CreateCarrierPrivilegeNumberApplicantResponse> CreateCarrierPrivilegeNumberApplicant(CreateCarrierPrivilegeNumberApplicantRequest req)
        {
            return InternalRequestAsync<CreateCarrierPrivilegeNumberApplicantResponse>(req, "CreateCarrierPrivilegeNumberApplicant");
        }

        /// <summary>
        /// 用于无限频率地呼叫坐席手机
        /// </summary>
        /// <param name="req"><see cref="CreateCarrierPrivilegeNumberApplicantRequest"/></param>
        /// <returns><see cref="CreateCarrierPrivilegeNumberApplicantResponse"/></returns>
        public CreateCarrierPrivilegeNumberApplicantResponse CreateCarrierPrivilegeNumberApplicantSync(CreateCarrierPrivilegeNumberApplicantRequest req)
        {
            return InternalRequestAsync<CreateCarrierPrivilegeNumberApplicantResponse>(req, "CreateCarrierPrivilegeNumberApplicant")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建公司资质申请（1、首次使用接口，建议先在云联络中心控制台查看各个资料模板:https://console.cloud.tencent.com/ccc/enterprise/update。2、参数中图片Url建议使用腾讯云Cos存储的临时链接）
        /// </summary>
        /// <param name="req"><see cref="CreateCompanyApplyRequest"/></param>
        /// <returns><see cref="CreateCompanyApplyResponse"/></returns>
        public Task<CreateCompanyApplyResponse> CreateCompanyApply(CreateCompanyApplyRequest req)
        {
            return InternalRequestAsync<CreateCompanyApplyResponse>(req, "CreateCompanyApply");
        }

        /// <summary>
        /// 创建公司资质申请（1、首次使用接口，建议先在云联络中心控制台查看各个资料模板:https://console.cloud.tencent.com/ccc/enterprise/update。2、参数中图片Url建议使用腾讯云Cos存储的临时链接）
        /// </summary>
        /// <param name="req"><see cref="CreateCompanyApplyRequest"/></param>
        /// <returns><see cref="CreateCompanyApplyResponse"/></returns>
        public CreateCompanyApplyResponse CreateCompanyApplySync(CreateCompanyApplyRequest req)
        {
            return InternalRequestAsync<CreateCompanyApplyResponse>(req, "CreateCompanyApply")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建话机账号
        /// </summary>
        /// <param name="req"><see cref="CreateExtensionRequest"/></param>
        /// <returns><see cref="CreateExtensionResponse"/></returns>
        public Task<CreateExtensionResponse> CreateExtension(CreateExtensionRequest req)
        {
            return InternalRequestAsync<CreateExtensionResponse>(req, "CreateExtension");
        }

        /// <summary>
        /// 创建话机账号
        /// </summary>
        /// <param name="req"><see cref="CreateExtensionRequest"/></param>
        /// <returns><see cref="CreateExtensionResponse"/></returns>
        public CreateExtensionResponse CreateExtensionSync(CreateExtensionRequest req)
        {
            return InternalRequestAsync<CreateExtensionResponse>(req, "CreateExtension")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建关联 IVR 的会话，仅高级版支持，目前支持呼入和自动外呼两种 IVR 类型。收到请求后 TCCC 会先尝试呼通被叫，然后进入 IVR 流程。
        /// </summary>
        /// <param name="req"><see cref="CreateIVRSessionRequest"/></param>
        /// <returns><see cref="CreateIVRSessionResponse"/></returns>
        public Task<CreateIVRSessionResponse> CreateIVRSession(CreateIVRSessionRequest req)
        {
            return InternalRequestAsync<CreateIVRSessionResponse>(req, "CreateIVRSession");
        }

        /// <summary>
        /// 创建关联 IVR 的会话，仅高级版支持，目前支持呼入和自动外呼两种 IVR 类型。收到请求后 TCCC 会先尝试呼通被叫，然后进入 IVR 流程。
        /// </summary>
        /// <param name="req"><see cref="CreateIVRSessionRequest"/></param>
        /// <returns><see cref="CreateIVRSessionResponse"/></returns>
        public CreateIVRSessionResponse CreateIVRSessionSync(CreateIVRSessionRequest req)
        {
            return InternalRequestAsync<CreateIVRSessionResponse>(req, "CreateIVRSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建客户自携号码接入审核
        /// </summary>
        /// <param name="req"><see cref="CreateOwnNumberApplyRequest"/></param>
        /// <returns><see cref="CreateOwnNumberApplyResponse"/></returns>
        public Task<CreateOwnNumberApplyResponse> CreateOwnNumberApply(CreateOwnNumberApplyRequest req)
        {
            return InternalRequestAsync<CreateOwnNumberApplyResponse>(req, "CreateOwnNumberApply");
        }

        /// <summary>
        /// 创建客户自携号码接入审核
        /// </summary>
        /// <param name="req"><see cref="CreateOwnNumberApplyRequest"/></param>
        /// <returns><see cref="CreateOwnNumberApplyResponse"/></returns>
        public CreateOwnNumberApplyResponse CreateOwnNumberApplySync(CreateOwnNumberApplyRequest req)
        {
            return InternalRequestAsync<CreateOwnNumberApplyResponse>(req, "CreateOwnNumberApply")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="CreatePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="CreatePredictiveDialingCampaignResponse"/></returns>
        public Task<CreatePredictiveDialingCampaignResponse> CreatePredictiveDialingCampaign(CreatePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<CreatePredictiveDialingCampaignResponse>(req, "CreatePredictiveDialingCampaign");
        }

        /// <summary>
        /// 创建预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="CreatePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="CreatePredictiveDialingCampaignResponse"/></returns>
        public CreatePredictiveDialingCampaignResponse CreatePredictiveDialingCampaignSync(CreatePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<CreatePredictiveDialingCampaignResponse>(req, "CreatePredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 SDK 登录 Token。
        /// </summary>
        /// <param name="req"><see cref="CreateSDKLoginTokenRequest"/></param>
        /// <returns><see cref="CreateSDKLoginTokenResponse"/></returns>
        public Task<CreateSDKLoginTokenResponse> CreateSDKLoginToken(CreateSDKLoginTokenRequest req)
        {
            return InternalRequestAsync<CreateSDKLoginTokenResponse>(req, "CreateSDKLoginToken");
        }

        /// <summary>
        /// 创建 SDK 登录 Token。
        /// </summary>
        /// <param name="req"><see cref="CreateSDKLoginTokenRequest"/></param>
        /// <returns><see cref="CreateSDKLoginTokenResponse"/></returns>
        public CreateSDKLoginTokenResponse CreateSDKLoginTokenSync(CreateSDKLoginTokenRequest req)
        {
            return InternalRequestAsync<CreateSDKLoginTokenResponse>(req, "CreateSDKLoginToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建客服账号。
        /// </summary>
        /// <param name="req"><see cref="CreateStaffRequest"/></param>
        /// <returns><see cref="CreateStaffResponse"/></returns>
        public Task<CreateStaffResponse> CreateStaff(CreateStaffRequest req)
        {
            return InternalRequestAsync<CreateStaffResponse>(req, "CreateStaff");
        }

        /// <summary>
        /// 创建客服账号。
        /// </summary>
        /// <param name="req"><see cref="CreateStaffRequest"/></param>
        /// <returns><see cref="CreateStaffResponse"/></returns>
        public CreateStaffResponse CreateStaffSync(CreateStaffRequest req)
        {
            return InternalRequestAsync<CreateStaffResponse>(req, "CreateStaff")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建用户数据签名
        /// </summary>
        /// <param name="req"><see cref="CreateUserSigRequest"/></param>
        /// <returns><see cref="CreateUserSigResponse"/></returns>
        public Task<CreateUserSigResponse> CreateUserSig(CreateUserSigRequest req)
        {
            return InternalRequestAsync<CreateUserSigResponse>(req, "CreateUserSig");
        }

        /// <summary>
        /// 创建用户数据签名
        /// </summary>
        /// <param name="req"><see cref="CreateUserSigRequest"/></param>
        /// <returns><see cref="CreateUserSigResponse"/></returns>
        public CreateUserSigResponse CreateUserSigSync(CreateUserSigRequest req)
        {
            return InternalRequestAsync<CreateUserSigResponse>(req, "CreateUserSig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除技能组
        /// </summary>
        /// <param name="req"><see cref="DeleteCCCSkillGroupRequest"/></param>
        /// <returns><see cref="DeleteCCCSkillGroupResponse"/></returns>
        public Task<DeleteCCCSkillGroupResponse> DeleteCCCSkillGroup(DeleteCCCSkillGroupRequest req)
        {
            return InternalRequestAsync<DeleteCCCSkillGroupResponse>(req, "DeleteCCCSkillGroup");
        }

        /// <summary>
        /// 删除技能组
        /// </summary>
        /// <param name="req"><see cref="DeleteCCCSkillGroupRequest"/></param>
        /// <returns><see cref="DeleteCCCSkillGroupResponse"/></returns>
        public DeleteCCCSkillGroupResponse DeleteCCCSkillGroupSync(DeleteCCCSkillGroupRequest req)
        {
            return InternalRequestAsync<DeleteCCCSkillGroupResponse>(req, "DeleteCCCSkillGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除话机账号
        /// </summary>
        /// <param name="req"><see cref="DeleteExtensionRequest"/></param>
        /// <returns><see cref="DeleteExtensionResponse"/></returns>
        public Task<DeleteExtensionResponse> DeleteExtension(DeleteExtensionRequest req)
        {
            return InternalRequestAsync<DeleteExtensionResponse>(req, "DeleteExtension");
        }

        /// <summary>
        /// 删除话机账号
        /// </summary>
        /// <param name="req"><see cref="DeleteExtensionRequest"/></param>
        /// <returns><see cref="DeleteExtensionResponse"/></returns>
        public DeleteExtensionResponse DeleteExtensionSync(DeleteExtensionRequest req)
        {
            return InternalRequestAsync<DeleteExtensionResponse>(req, "DeleteExtension")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="DeletePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="DeletePredictiveDialingCampaignResponse"/></returns>
        public Task<DeletePredictiveDialingCampaignResponse> DeletePredictiveDialingCampaign(DeletePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<DeletePredictiveDialingCampaignResponse>(req, "DeletePredictiveDialingCampaign");
        }

        /// <summary>
        /// 删除预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="DeletePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="DeletePredictiveDialingCampaignResponse"/></returns>
        public DeletePredictiveDialingCampaignResponse DeletePredictiveDialingCampaignSync(DeletePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<DeletePredictiveDialingCampaignResponse>(req, "DeletePredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除坐席信息
        /// </summary>
        /// <param name="req"><see cref="DeleteStaffRequest"/></param>
        /// <returns><see cref="DeleteStaffResponse"/></returns>
        public Task<DeleteStaffResponse> DeleteStaff(DeleteStaffRequest req)
        {
            return InternalRequestAsync<DeleteStaffResponse>(req, "DeleteStaff");
        }

        /// <summary>
        /// 删除坐席信息
        /// </summary>
        /// <param name="req"><see cref="DeleteStaffRequest"/></param>
        /// <returns><see cref="DeleteStaffResponse"/></returns>
        public DeleteStaffResponse DeleteStaffSync(DeleteStaffRequest req)
        {
            return InternalRequestAsync<DeleteStaffResponse>(req, "DeleteStaff")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于分页查询指定实例（SdkAppId）下已配置的智能体信息列表，包括智能体ID和名称等基本信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIAgentInfoListRequest"/></param>
        /// <returns><see cref="DescribeAIAgentInfoListResponse"/></returns>
        public Task<DescribeAIAgentInfoListResponse> DescribeAIAgentInfoList(DescribeAIAgentInfoListRequest req)
        {
            return InternalRequestAsync<DescribeAIAgentInfoListResponse>(req, "DescribeAIAgentInfoList");
        }

        /// <summary>
        /// 本接口用于分页查询指定实例（SdkAppId）下已配置的智能体信息列表，包括智能体ID和名称等基本信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIAgentInfoListRequest"/></param>
        /// <returns><see cref="DescribeAIAgentInfoListResponse"/></returns>
        public DescribeAIAgentInfoListResponse DescribeAIAgentInfoListSync(DescribeAIAgentInfoListRequest req)
        {
            return InternalRequestAsync<DescribeAIAgentInfoListResponse>(req, "DescribeAIAgentInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取 AI 会话分析结果
        /// </summary>
        /// <param name="req"><see cref="DescribeAIAnalysisResultRequest"/></param>
        /// <returns><see cref="DescribeAIAnalysisResultResponse"/></returns>
        public Task<DescribeAIAnalysisResultResponse> DescribeAIAnalysisResult(DescribeAIAnalysisResultRequest req)
        {
            return InternalRequestAsync<DescribeAIAnalysisResultResponse>(req, "DescribeAIAnalysisResult");
        }

        /// <summary>
        /// 获取 AI 会话分析结果
        /// </summary>
        /// <param name="req"><see cref="DescribeAIAnalysisResultRequest"/></param>
        /// <returns><see cref="DescribeAIAnalysisResultResponse"/></returns>
        public DescribeAIAnalysisResultResponse DescribeAIAnalysisResultSync(DescribeAIAnalysisResultRequest req)
        {
            return InternalRequestAsync<DescribeAIAnalysisResultResponse>(req, "DescribeAIAnalysisResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于：在语音智能体通话结束后，通过 Session ID 查询指定会话的 **话后标签** 结果。相关话后标签需提前在管理端完成配置，具体说明请参见 [话后标签](https://cloud.tencent.com/document/product/679/119800) 。
        /// </summary>
        /// <param name="req"><see cref="DescribeAICallExtractResultRequest"/></param>
        /// <returns><see cref="DescribeAICallExtractResultResponse"/></returns>
        public Task<DescribeAICallExtractResultResponse> DescribeAICallExtractResult(DescribeAICallExtractResultRequest req)
        {
            return InternalRequestAsync<DescribeAICallExtractResultResponse>(req, "DescribeAICallExtractResult");
        }

        /// <summary>
        /// 本接口用于：在语音智能体通话结束后，通过 Session ID 查询指定会话的 **话后标签** 结果。相关话后标签需提前在管理端完成配置，具体说明请参见 [话后标签](https://cloud.tencent.com/document/product/679/119800) 。
        /// </summary>
        /// <param name="req"><see cref="DescribeAICallExtractResultRequest"/></param>
        /// <returns><see cref="DescribeAICallExtractResultResponse"/></returns>
        public DescribeAICallExtractResultResponse DescribeAICallExtractResultSync(DescribeAICallExtractResultRequest req)
        {
            return InternalRequestAsync<DescribeAICallExtractResultResponse>(req, "DescribeAICallExtractResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取AI 会话交互事件流
        /// </summary>
        /// <param name="req"><see cref="DescribeAICallInteractionRecordsRequest"/></param>
        /// <returns><see cref="DescribeAICallInteractionRecordsResponse"/></returns>
        public Task<DescribeAICallInteractionRecordsResponse> DescribeAICallInteractionRecords(DescribeAICallInteractionRecordsRequest req)
        {
            return InternalRequestAsync<DescribeAICallInteractionRecordsResponse>(req, "DescribeAICallInteractionRecords");
        }

        /// <summary>
        /// 获取AI 会话交互事件流
        /// </summary>
        /// <param name="req"><see cref="DescribeAICallInteractionRecordsRequest"/></param>
        /// <returns><see cref="DescribeAICallInteractionRecordsResponse"/></returns>
        public DescribeAICallInteractionRecordsResponse DescribeAICallInteractionRecordsSync(DescribeAICallInteractionRecordsRequest req)
        {
            return InternalRequestAsync<DescribeAICallInteractionRecordsResponse>(req, "DescribeAICallInteractionRecords")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 调用该接口，可以通过 Session ID 查询指定会话在特定时间段内，AI服务的处理时延明细与统计数据，时延信息包括：
        /// - 端到端（ETE）时延：统计从用户语音输入到 AI 返回完整响应的整体耗时。
        /// - 自动语音识别（ASR）时延：统计语音输入被识别为文本所需的处理耗时。
        /// - 大语言模型（LLM）时延：统计 AI 模型生成文本内容的推理耗时。
        /// - 语音合成（TTS）时延：统计文本转换为语音音频的合成耗时。
        /// </summary>
        /// <param name="req"><see cref="DescribeAILatencyRequest"/></param>
        /// <returns><see cref="DescribeAILatencyResponse"/></returns>
        public Task<DescribeAILatencyResponse> DescribeAILatency(DescribeAILatencyRequest req)
        {
            return InternalRequestAsync<DescribeAILatencyResponse>(req, "DescribeAILatency");
        }

        /// <summary>
        /// 调用该接口，可以通过 Session ID 查询指定会话在特定时间段内，AI服务的处理时延明细与统计数据，时延信息包括：
        /// - 端到端（ETE）时延：统计从用户语音输入到 AI 返回完整响应的整体耗时。
        /// - 自动语音识别（ASR）时延：统计语音输入被识别为文本所需的处理耗时。
        /// - 大语言模型（LLM）时延：统计 AI 模型生成文本内容的推理耗时。
        /// - 语音合成（TTS）时延：统计文本转换为语音音频的合成耗时。
        /// </summary>
        /// <param name="req"><see cref="DescribeAILatencyRequest"/></param>
        /// <returns><see cref="DescribeAILatencyResponse"/></returns>
        public DescribeAILatencyResponse DescribeAILatencySync(DescribeAILatencyRequest req)
        {
            return InternalRequestAsync<DescribeAILatencyResponse>(req, "DescribeAILatency")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询生效运营商白名单规则
        /// </summary>
        /// <param name="req"><see cref="DescribeActiveCarrierPrivilegeNumberRequest"/></param>
        /// <returns><see cref="DescribeActiveCarrierPrivilegeNumberResponse"/></returns>
        public Task<DescribeActiveCarrierPrivilegeNumberResponse> DescribeActiveCarrierPrivilegeNumber(DescribeActiveCarrierPrivilegeNumberRequest req)
        {
            return InternalRequestAsync<DescribeActiveCarrierPrivilegeNumberResponse>(req, "DescribeActiveCarrierPrivilegeNumber");
        }

        /// <summary>
        /// 查询生效运营商白名单规则
        /// </summary>
        /// <param name="req"><see cref="DescribeActiveCarrierPrivilegeNumberRequest"/></param>
        /// <returns><see cref="DescribeActiveCarrierPrivilegeNumberResponse"/></returns>
        public DescribeActiveCarrierPrivilegeNumberResponse DescribeActiveCarrierPrivilegeNumberSync(DescribeActiveCarrierPrivilegeNumberRequest req)
        {
            return InternalRequestAsync<DescribeActiveCarrierPrivilegeNumberResponse>(req, "DescribeActiveCarrierPrivilegeNumber")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 座席巡航式外呼任务
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentCruiseDialingCampaignRequest"/></param>
        /// <returns><see cref="DescribeAgentCruiseDialingCampaignResponse"/></returns>
        public Task<DescribeAgentCruiseDialingCampaignResponse> DescribeAgentCruiseDialingCampaign(DescribeAgentCruiseDialingCampaignRequest req)
        {
            return InternalRequestAsync<DescribeAgentCruiseDialingCampaignResponse>(req, "DescribeAgentCruiseDialingCampaign");
        }

        /// <summary>
        /// 查询 座席巡航式外呼任务
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentCruiseDialingCampaignRequest"/></param>
        /// <returns><see cref="DescribeAgentCruiseDialingCampaignResponse"/></returns>
        public DescribeAgentCruiseDialingCampaignResponse DescribeAgentCruiseDialingCampaignSync(DescribeAgentCruiseDialingCampaignRequest req)
        {
            return InternalRequestAsync<DescribeAgentCruiseDialingCampaignResponse>(req, "DescribeAgentCruiseDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于通过 TaskId 查询**自动外呼任务的详细信息**，包括任务基础配置、起止时间、外呼名单、执行状态以及实际通话情况等。
        /// 该接口通常与 [创建批量自动外呼任务](https://cloud.tencent.com/document/product/679/69194) 配合使用，用于在任务创建后查看任务配置是否生效、任务当前状态，以及后续执行过程中的实时进展。
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="DescribeAutoCalloutTaskResponse"/></returns>
        public Task<DescribeAutoCalloutTaskResponse> DescribeAutoCalloutTask(DescribeAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<DescribeAutoCalloutTaskResponse>(req, "DescribeAutoCalloutTask");
        }

        /// <summary>
        /// 用于通过 TaskId 查询**自动外呼任务的详细信息**，包括任务基础配置、起止时间、外呼名单、执行状态以及实际通话情况等。
        /// 该接口通常与 [创建批量自动外呼任务](https://cloud.tencent.com/document/product/679/69194) 配合使用，用于在任务创建后查看任务配置是否生效、任务当前状态，以及后续执行过程中的实时进展。
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="DescribeAutoCalloutTaskResponse"/></returns>
        public DescribeAutoCalloutTaskResponse DescribeAutoCalloutTaskSync(DescribeAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<DescribeAutoCalloutTaskResponse>(req, "DescribeAutoCalloutTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量查询自动外呼任务
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoCalloutTasksRequest"/></param>
        /// <returns><see cref="DescribeAutoCalloutTasksResponse"/></returns>
        public Task<DescribeAutoCalloutTasksResponse> DescribeAutoCalloutTasks(DescribeAutoCalloutTasksRequest req)
        {
            return InternalRequestAsync<DescribeAutoCalloutTasksResponse>(req, "DescribeAutoCalloutTasks");
        }

        /// <summary>
        /// 批量查询自动外呼任务
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoCalloutTasksRequest"/></param>
        /// <returns><see cref="DescribeAutoCalloutTasksResponse"/></returns>
        public DescribeAutoCalloutTasksResponse DescribeAutoCalloutTasksSync(DescribeAutoCalloutTasksRequest req)
        {
            return InternalRequestAsync<DescribeAutoCalloutTasksResponse>(req, "DescribeAutoCalloutTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取用户购买信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCCCBuyInfoListRequest"/></param>
        /// <returns><see cref="DescribeCCCBuyInfoListResponse"/></returns>
        public Task<DescribeCCCBuyInfoListResponse> DescribeCCCBuyInfoList(DescribeCCCBuyInfoListRequest req)
        {
            return InternalRequestAsync<DescribeCCCBuyInfoListResponse>(req, "DescribeCCCBuyInfoList");
        }

        /// <summary>
        /// 获取用户购买信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCCCBuyInfoListRequest"/></param>
        /// <returns><see cref="DescribeCCCBuyInfoListResponse"/></returns>
        public DescribeCCCBuyInfoListResponse DescribeCCCBuyInfoListSync(DescribeCCCBuyInfoListRequest req)
        {
            return InternalRequestAsync<DescribeCCCBuyInfoListResponse>(req, "DescribeCCCBuyInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取呼入实时数据统计指标
        /// </summary>
        /// <param name="req"><see cref="DescribeCallInMetricsRequest"/></param>
        /// <returns><see cref="DescribeCallInMetricsResponse"/></returns>
        public Task<DescribeCallInMetricsResponse> DescribeCallInMetrics(DescribeCallInMetricsRequest req)
        {
            return InternalRequestAsync<DescribeCallInMetricsResponse>(req, "DescribeCallInMetrics");
        }

        /// <summary>
        /// 获取呼入实时数据统计指标
        /// </summary>
        /// <param name="req"><see cref="DescribeCallInMetricsRequest"/></param>
        /// <returns><see cref="DescribeCallInMetricsResponse"/></returns>
        public DescribeCallInMetricsResponse DescribeCallInMetricsSync(DescribeCallInMetricsRequest req)
        {
            return InternalRequestAsync<DescribeCallInMetricsResponse>(req, "DescribeCallInMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单状态
        /// </summary>
        /// <param name="req"><see cref="DescribeCarrierPrivilegeNumberApplicantsRequest"/></param>
        /// <returns><see cref="DescribeCarrierPrivilegeNumberApplicantsResponse"/></returns>
        public Task<DescribeCarrierPrivilegeNumberApplicantsResponse> DescribeCarrierPrivilegeNumberApplicants(DescribeCarrierPrivilegeNumberApplicantsRequest req)
        {
            return InternalRequestAsync<DescribeCarrierPrivilegeNumberApplicantsResponse>(req, "DescribeCarrierPrivilegeNumberApplicants");
        }

        /// <summary>
        /// 查询单状态
        /// </summary>
        /// <param name="req"><see cref="DescribeCarrierPrivilegeNumberApplicantsRequest"/></param>
        /// <returns><see cref="DescribeCarrierPrivilegeNumberApplicantsResponse"/></returns>
        public DescribeCarrierPrivilegeNumberApplicantsResponse DescribeCarrierPrivilegeNumberApplicantsSync(DescribeCarrierPrivilegeNumberApplicantsRequest req)
        {
            return InternalRequestAsync<DescribeCarrierPrivilegeNumberApplicantsResponse>(req, "DescribeCarrierPrivilegeNumberApplicants")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定服务记录文本聊天内容，需要先使用查询在线客服记录（DescribeIMCdrs） API 获取服务记录 SessionId。
        /// 
        /// 文本聊天记录只保存了 1 年内的，1 年之前会自动清理。
        /// </summary>
        /// <param name="req"><see cref="DescribeChatMessagesRequest"/></param>
        /// <returns><see cref="DescribeChatMessagesResponse"/></returns>
        public Task<DescribeChatMessagesResponse> DescribeChatMessages(DescribeChatMessagesRequest req)
        {
            return InternalRequestAsync<DescribeChatMessagesResponse>(req, "DescribeChatMessages");
        }

        /// <summary>
        /// 获取指定服务记录文本聊天内容，需要先使用查询在线客服记录（DescribeIMCdrs） API 获取服务记录 SessionId。
        /// 
        /// 文本聊天记录只保存了 1 年内的，1 年之前会自动清理。
        /// </summary>
        /// <param name="req"><see cref="DescribeChatMessagesRequest"/></param>
        /// <returns><see cref="DescribeChatMessagesResponse"/></returns>
        public DescribeChatMessagesResponse DescribeChatMessagesSync(DescribeChatMessagesRequest req)
        {
            return InternalRequestAsync<DescribeChatMessagesResponse>(req, "DescribeChatMessages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询公司资质申请列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCompanyListRequest"/></param>
        /// <returns><see cref="DescribeCompanyListResponse"/></returns>
        public Task<DescribeCompanyListResponse> DescribeCompanyList(DescribeCompanyListRequest req)
        {
            return InternalRequestAsync<DescribeCompanyListResponse>(req, "DescribeCompanyList");
        }

        /// <summary>
        /// 查询公司资质申请列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCompanyListRequest"/></param>
        /// <returns><see cref="DescribeCompanyListResponse"/></returns>
        public DescribeCompanyListResponse DescribeCompanyListSync(DescribeCompanyListRequest req)
        {
            return InternalRequestAsync<DescribeCompanyListResponse>(req, "DescribeCompanyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取话机信息
        /// </summary>
        /// <param name="req"><see cref="DescribeExtensionRequest"/></param>
        /// <returns><see cref="DescribeExtensionResponse"/></returns>
        public Task<DescribeExtensionResponse> DescribeExtension(DescribeExtensionRequest req)
        {
            return InternalRequestAsync<DescribeExtensionResponse>(req, "DescribeExtension");
        }

        /// <summary>
        /// 获取话机信息
        /// </summary>
        /// <param name="req"><see cref="DescribeExtensionRequest"/></param>
        /// <returns><see cref="DescribeExtensionResponse"/></returns>
        public DescribeExtensionResponse DescribeExtensionSync(DescribeExtensionRequest req)
        {
            return InternalRequestAsync<DescribeExtensionResponse>(req, "DescribeExtension")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询话机列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeExtensionsRequest"/></param>
        /// <returns><see cref="DescribeExtensionsResponse"/></returns>
        public Task<DescribeExtensionsResponse> DescribeExtensions(DescribeExtensionsRequest req)
        {
            return InternalRequestAsync<DescribeExtensionsResponse>(req, "DescribeExtensions");
        }

        /// <summary>
        /// 查询话机列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeExtensionsRequest"/></param>
        /// <returns><see cref="DescribeExtensionsResponse"/></returns>
        public DescribeExtensionsResponse DescribeExtensionsSync(DescribeExtensionsRequest req)
        {
            return InternalRequestAsync<DescribeExtensionsResponse>(req, "DescribeExtensions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取闪信记录列表
        /// </summary>
        /// <param name="req"><see cref="DescribeFlashSMSListRequest"/></param>
        /// <returns><see cref="DescribeFlashSMSListResponse"/></returns>
        public Task<DescribeFlashSMSListResponse> DescribeFlashSMSList(DescribeFlashSMSListRequest req)
        {
            return InternalRequestAsync<DescribeFlashSMSListResponse>(req, "DescribeFlashSMSList");
        }

        /// <summary>
        /// 获取闪信记录列表
        /// </summary>
        /// <param name="req"><see cref="DescribeFlashSMSListRequest"/></param>
        /// <returns><see cref="DescribeFlashSMSListResponse"/></returns>
        public DescribeFlashSMSListResponse DescribeFlashSMSListSync(DescribeFlashSMSListRequest req)
        {
            return InternalRequestAsync<DescribeFlashSMSListResponse>(req, "DescribeFlashSMSList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取包括全媒体和文本会话两种类型的服务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeIMCdrListRequest"/></param>
        /// <returns><see cref="DescribeIMCdrListResponse"/></returns>
        public Task<DescribeIMCdrListResponse> DescribeIMCdrList(DescribeIMCdrListRequest req)
        {
            return InternalRequestAsync<DescribeIMCdrListResponse>(req, "DescribeIMCdrList");
        }

        /// <summary>
        /// 获取包括全媒体和文本会话两种类型的服务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeIMCdrListRequest"/></param>
        /// <returns><see cref="DescribeIMCdrListResponse"/></returns>
        public DescribeIMCdrListResponse DescribeIMCdrListSync(DescribeIMCdrListRequest req)
        {
            return InternalRequestAsync<DescribeIMCdrListResponse>(req, "DescribeIMCdrList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取包括全媒体和文本会话两种类型的服务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeIMCdrsRequest"/></param>
        /// <returns><see cref="DescribeIMCdrsResponse"/></returns>
        public Task<DescribeIMCdrsResponse> DescribeIMCdrs(DescribeIMCdrsRequest req)
        {
            return InternalRequestAsync<DescribeIMCdrsResponse>(req, "DescribeIMCdrs");
        }

        /// <summary>
        /// 获取包括全媒体和文本会话两种类型的服务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeIMCdrsRequest"/></param>
        /// <returns><see cref="DescribeIMCdrsResponse"/></returns>
        public DescribeIMCdrsResponse DescribeIMCdrsSync(DescribeIMCdrsRequest req)
        {
            return InternalRequestAsync<DescribeIMCdrsResponse>(req, "DescribeIMCdrs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询IVR音频文件列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeIvrAudioListRequest"/></param>
        /// <returns><see cref="DescribeIvrAudioListResponse"/></returns>
        public Task<DescribeIvrAudioListResponse> DescribeIvrAudioList(DescribeIvrAudioListRequest req)
        {
            return InternalRequestAsync<DescribeIvrAudioListResponse>(req, "DescribeIvrAudioList");
        }

        /// <summary>
        /// 查询IVR音频文件列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeIvrAudioListRequest"/></param>
        /// <returns><see cref="DescribeIvrAudioListResponse"/></returns>
        public DescribeIvrAudioListResponse DescribeIvrAudioListSync(DescribeIvrAudioListRequest req)
        {
            return InternalRequestAsync<DescribeIvrAudioListResponse>(req, "DescribeIvrAudioList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询号码列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNumbersRequest"/></param>
        /// <returns><see cref="DescribeNumbersResponse"/></returns>
        public Task<DescribeNumbersResponse> DescribeNumbers(DescribeNumbersRequest req)
        {
            return InternalRequestAsync<DescribeNumbersResponse>(req, "DescribeNumbers");
        }

        /// <summary>
        /// 查询号码列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNumbersRequest"/></param>
        /// <returns><see cref="DescribeNumbersResponse"/></returns>
        public DescribeNumbersResponse DescribeNumbersSync(DescribeNumbersRequest req)
        {
            return InternalRequestAsync<DescribeNumbersResponse>(req, "DescribeNumbers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取当前正在通话的会话列表
        /// </summary>
        /// <param name="req"><see cref="DescribePSTNActiveSessionListRequest"/></param>
        /// <returns><see cref="DescribePSTNActiveSessionListResponse"/></returns>
        public Task<DescribePSTNActiveSessionListResponse> DescribePSTNActiveSessionList(DescribePSTNActiveSessionListRequest req)
        {
            return InternalRequestAsync<DescribePSTNActiveSessionListResponse>(req, "DescribePSTNActiveSessionList");
        }

        /// <summary>
        /// 获取当前正在通话的会话列表
        /// </summary>
        /// <param name="req"><see cref="DescribePSTNActiveSessionListRequest"/></param>
        /// <returns><see cref="DescribePSTNActiveSessionListResponse"/></returns>
        public DescribePSTNActiveSessionListResponse DescribePSTNActiveSessionListSync(DescribePSTNActiveSessionListRequest req)
        {
            return InternalRequestAsync<DescribePSTNActiveSessionListResponse>(req, "DescribePSTNActiveSessionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="DescribePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="DescribePredictiveDialingCampaignResponse"/></returns>
        public Task<DescribePredictiveDialingCampaignResponse> DescribePredictiveDialingCampaign(DescribePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<DescribePredictiveDialingCampaignResponse>(req, "DescribePredictiveDialingCampaign");
        }

        /// <summary>
        /// 查询预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="DescribePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="DescribePredictiveDialingCampaignResponse"/></returns>
        public DescribePredictiveDialingCampaignResponse DescribePredictiveDialingCampaignSync(DescribePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<DescribePredictiveDialingCampaignResponse>(req, "DescribePredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询预测式外呼任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribePredictiveDialingCampaignsRequest"/></param>
        /// <returns><see cref="DescribePredictiveDialingCampaignsResponse"/></returns>
        public Task<DescribePredictiveDialingCampaignsResponse> DescribePredictiveDialingCampaigns(DescribePredictiveDialingCampaignsRequest req)
        {
            return InternalRequestAsync<DescribePredictiveDialingCampaignsResponse>(req, "DescribePredictiveDialingCampaigns");
        }

        /// <summary>
        /// 查询预测式外呼任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribePredictiveDialingCampaignsRequest"/></param>
        /// <returns><see cref="DescribePredictiveDialingCampaignsResponse"/></returns>
        public DescribePredictiveDialingCampaignsResponse DescribePredictiveDialingCampaignsSync(DescribePredictiveDialingCampaignsRequest req)
        {
            return InternalRequestAsync<DescribePredictiveDialingCampaignsResponse>(req, "DescribePredictiveDialingCampaigns")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询预测式外呼呼叫列表
        /// </summary>
        /// <param name="req"><see cref="DescribePredictiveDialingSessionsRequest"/></param>
        /// <returns><see cref="DescribePredictiveDialingSessionsResponse"/></returns>
        public Task<DescribePredictiveDialingSessionsResponse> DescribePredictiveDialingSessions(DescribePredictiveDialingSessionsRequest req)
        {
            return InternalRequestAsync<DescribePredictiveDialingSessionsResponse>(req, "DescribePredictiveDialingSessions");
        }

        /// <summary>
        /// 查询预测式外呼呼叫列表
        /// </summary>
        /// <param name="req"><see cref="DescribePredictiveDialingSessionsRequest"/></param>
        /// <returns><see cref="DescribePredictiveDialingSessionsResponse"/></returns>
        public DescribePredictiveDialingSessionsResponse DescribePredictiveDialingSessionsSync(DescribePredictiveDialingSessionsRequest req)
        {
            return InternalRequestAsync<DescribePredictiveDialingSessionsResponse>(req, "DescribePredictiveDialingSessions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取主被叫受保护的电话服务记录与录音
        /// </summary>
        /// <param name="req"><see cref="DescribeProtectedTelCdrRequest"/></param>
        /// <returns><see cref="DescribeProtectedTelCdrResponse"/></returns>
        public Task<DescribeProtectedTelCdrResponse> DescribeProtectedTelCdr(DescribeProtectedTelCdrRequest req)
        {
            return InternalRequestAsync<DescribeProtectedTelCdrResponse>(req, "DescribeProtectedTelCdr");
        }

        /// <summary>
        /// 获取主被叫受保护的电话服务记录与录音
        /// </summary>
        /// <param name="req"><see cref="DescribeProtectedTelCdrRequest"/></param>
        /// <returns><see cref="DescribeProtectedTelCdrResponse"/></returns>
        public DescribeProtectedTelCdrResponse DescribeProtectedTelCdrSync(DescribeProtectedTelCdrRequest req)
        {
            return InternalRequestAsync<DescribeProtectedTelCdrResponse>(req, "DescribeProtectedTelCdr")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口用于在通话结束后，通过 session id 和时间戳，查询单一通话的通话详情。包括：主被叫信息、录音等。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionDetailRequest"/></param>
        /// <returns><see cref="DescribeSessionDetailResponse"/></returns>
        public Task<DescribeSessionDetailResponse> DescribeSessionDetail(DescribeSessionDetailRequest req)
        {
            return InternalRequestAsync<DescribeSessionDetailResponse>(req, "DescribeSessionDetail");
        }

        /// <summary>
        /// 此接口用于在通话结束后，通过 session id 和时间戳，查询单一通话的通话详情。包括：主被叫信息、录音等。
        /// </summary>
        /// <param name="req"><see cref="DescribeSessionDetailRequest"/></param>
        /// <returns><see cref="DescribeSessionDetailResponse"/></returns>
        public DescribeSessionDetailResponse DescribeSessionDetailSync(DescribeSessionDetailRequest req)
        {
            return InternalRequestAsync<DescribeSessionDetailResponse>(req, "DescribeSessionDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取技能组信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSkillGroupInfoListRequest"/></param>
        /// <returns><see cref="DescribeSkillGroupInfoListResponse"/></returns>
        public Task<DescribeSkillGroupInfoListResponse> DescribeSkillGroupInfoList(DescribeSkillGroupInfoListRequest req)
        {
            return InternalRequestAsync<DescribeSkillGroupInfoListResponse>(req, "DescribeSkillGroupInfoList");
        }

        /// <summary>
        /// 获取技能组信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSkillGroupInfoListRequest"/></param>
        /// <returns><see cref="DescribeSkillGroupInfoListResponse"/></returns>
        public DescribeSkillGroupInfoListResponse DescribeSkillGroupInfoListSync(DescribeSkillGroupInfoListRequest req)
        {
            return InternalRequestAsync<DescribeSkillGroupInfoListResponse>(req, "DescribeSkillGroupInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取坐席信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeStaffInfoListRequest"/></param>
        /// <returns><see cref="DescribeStaffInfoListResponse"/></returns>
        public Task<DescribeStaffInfoListResponse> DescribeStaffInfoList(DescribeStaffInfoListRequest req)
        {
            return InternalRequestAsync<DescribeStaffInfoListResponse>(req, "DescribeStaffInfoList");
        }

        /// <summary>
        /// 获取坐席信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeStaffInfoListRequest"/></param>
        /// <returns><see cref="DescribeStaffInfoListResponse"/></returns>
        public DescribeStaffInfoListResponse DescribeStaffInfoListSync(DescribeStaffInfoListRequest req)
        {
            return InternalRequestAsync<DescribeStaffInfoListResponse>(req, "DescribeStaffInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询座席状态历史
        /// </summary>
        /// <param name="req"><see cref="DescribeStaffStatusHistoryRequest"/></param>
        /// <returns><see cref="DescribeStaffStatusHistoryResponse"/></returns>
        public Task<DescribeStaffStatusHistoryResponse> DescribeStaffStatusHistory(DescribeStaffStatusHistoryRequest req)
        {
            return InternalRequestAsync<DescribeStaffStatusHistoryResponse>(req, "DescribeStaffStatusHistory");
        }

        /// <summary>
        /// 查询座席状态历史
        /// </summary>
        /// <param name="req"><see cref="DescribeStaffStatusHistoryRequest"/></param>
        /// <returns><see cref="DescribeStaffStatusHistoryResponse"/></returns>
        public DescribeStaffStatusHistoryResponse DescribeStaffStatusHistorySync(DescribeStaffStatusHistoryRequest req)
        {
            return InternalRequestAsync<DescribeStaffStatusHistoryResponse>(req, "DescribeStaffStatusHistory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取坐席实时状态统计指标
        /// </summary>
        /// <param name="req"><see cref="DescribeStaffStatusMetricsRequest"/></param>
        /// <returns><see cref="DescribeStaffStatusMetricsResponse"/></returns>
        public Task<DescribeStaffStatusMetricsResponse> DescribeStaffStatusMetrics(DescribeStaffStatusMetricsRequest req)
        {
            return InternalRequestAsync<DescribeStaffStatusMetricsResponse>(req, "DescribeStaffStatusMetrics");
        }

        /// <summary>
        /// 获取坐席实时状态统计指标
        /// </summary>
        /// <param name="req"><see cref="DescribeStaffStatusMetricsRequest"/></param>
        /// <returns><see cref="DescribeStaffStatusMetricsResponse"/></returns>
        public DescribeStaffStatusMetricsResponse DescribeStaffStatusMetricsSync(DescribeStaffStatusMetricsRequest req)
        {
            return InternalRequestAsync<DescribeStaffStatusMetricsResponse>(req, "DescribeStaffStatusMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按实例获取电话消耗统计
        /// </summary>
        /// <param name="req"><see cref="DescribeTelCallInfoRequest"/></param>
        /// <returns><see cref="DescribeTelCallInfoResponse"/></returns>
        public Task<DescribeTelCallInfoResponse> DescribeTelCallInfo(DescribeTelCallInfoRequest req)
        {
            return InternalRequestAsync<DescribeTelCallInfoResponse>(req, "DescribeTelCallInfo");
        }

        /// <summary>
        /// 按实例获取电话消耗统计
        /// </summary>
        /// <param name="req"><see cref="DescribeTelCallInfoRequest"/></param>
        /// <returns><see cref="DescribeTelCallInfoResponse"/></returns>
        public DescribeTelCallInfoResponse DescribeTelCallInfoSync(DescribeTelCallInfoRequest req)
        {
            return InternalRequestAsync<DescribeTelCallInfoResponse>(req, "DescribeTelCallInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取电话服务记录与录音
        /// </summary>
        /// <param name="req"><see cref="DescribeTelCdrRequest"/></param>
        /// <returns><see cref="DescribeTelCdrResponse"/></returns>
        public Task<DescribeTelCdrResponse> DescribeTelCdr(DescribeTelCdrRequest req)
        {
            return InternalRequestAsync<DescribeTelCdrResponse>(req, "DescribeTelCdr");
        }

        /// <summary>
        /// 获取电话服务记录与录音
        /// </summary>
        /// <param name="req"><see cref="DescribeTelCdrRequest"/></param>
        /// <returns><see cref="DescribeTelCdrResponse"/></returns>
        public DescribeTelCdrResponse DescribeTelCdrSync(DescribeTelCdrRequest req)
        {
            return InternalRequestAsync<DescribeTelCdrResponse>(req, "DescribeTelCdr")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 拉取会话录音转文本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTelRecordAsrRequest"/></param>
        /// <returns><see cref="DescribeTelRecordAsrResponse"/></returns>
        public Task<DescribeTelRecordAsrResponse> DescribeTelRecordAsr(DescribeTelRecordAsrRequest req)
        {
            return InternalRequestAsync<DescribeTelRecordAsrResponse>(req, "DescribeTelRecordAsr");
        }

        /// <summary>
        /// 拉取会话录音转文本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTelRecordAsrRequest"/></param>
        /// <returns><see cref="DescribeTelRecordAsrResponse"/></returns>
        public DescribeTelRecordAsrResponse DescribeTelRecordAsrSync(DescribeTelRecordAsrRequest req)
        {
            return InternalRequestAsync<DescribeTelRecordAsrResponse>(req, "DescribeTelRecordAsr")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取 PSTN 会话信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTelSessionRequest"/></param>
        /// <returns><see cref="DescribeTelSessionResponse"/></returns>
        public Task<DescribeTelSessionResponse> DescribeTelSession(DescribeTelSessionRequest req)
        {
            return InternalRequestAsync<DescribeTelSessionResponse>(req, "DescribeTelSession");
        }

        /// <summary>
        /// 获取 PSTN 会话信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTelSessionRequest"/></param>
        /// <returns><see cref="DescribeTelSessionResponse"/></returns>
        public DescribeTelSessionResponse DescribeTelSessionSync(DescribeTelSessionRequest req)
        {
            return InternalRequestAsync<DescribeTelSessionResponse>(req, "DescribeTelSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停用号码
        /// </summary>
        /// <param name="req"><see cref="DisableCCCPhoneNumberRequest"/></param>
        /// <returns><see cref="DisableCCCPhoneNumberResponse"/></returns>
        public Task<DisableCCCPhoneNumberResponse> DisableCCCPhoneNumber(DisableCCCPhoneNumberRequest req)
        {
            return InternalRequestAsync<DisableCCCPhoneNumberResponse>(req, "DisableCCCPhoneNumber");
        }

        /// <summary>
        /// 停用号码
        /// </summary>
        /// <param name="req"><see cref="DisableCCCPhoneNumberRequest"/></param>
        /// <returns><see cref="DisableCCCPhoneNumberResponse"/></returns>
        public DisableCCCPhoneNumberResponse DisableCCCPhoneNumberSync(DisableCCCPhoneNumberRequest req)
        {
            return InternalRequestAsync<DisableCCCPhoneNumberResponse>(req, "DisableCCCPhoneNumber")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 强制客服下线
        /// </summary>
        /// <param name="req"><see cref="ForceMemberOfflineRequest"/></param>
        /// <returns><see cref="ForceMemberOfflineResponse"/></returns>
        public Task<ForceMemberOfflineResponse> ForceMemberOffline(ForceMemberOfflineRequest req)
        {
            return InternalRequestAsync<ForceMemberOfflineResponse>(req, "ForceMemberOffline");
        }

        /// <summary>
        /// 强制客服下线
        /// </summary>
        /// <param name="req"><see cref="ForceMemberOfflineRequest"/></param>
        /// <returns><see cref="ForceMemberOfflineResponse"/></returns>
        public ForceMemberOfflineResponse ForceMemberOfflineSync(ForceMemberOfflineRequest req)
        {
            return InternalRequestAsync<ForceMemberOfflineResponse>(req, "ForceMemberOffline")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 挂断电话
        /// </summary>
        /// <param name="req"><see cref="HangUpCallRequest"/></param>
        /// <returns><see cref="HangUpCallResponse"/></returns>
        public Task<HangUpCallResponse> HangUpCall(HangUpCallRequest req)
        {
            return InternalRequestAsync<HangUpCallResponse>(req, "HangUpCall");
        }

        /// <summary>
        /// 挂断电话
        /// </summary>
        /// <param name="req"><see cref="HangUpCallRequest"/></param>
        /// <returns><see cref="HangUpCallResponse"/></returns>
        public HangUpCallResponse HangUpCallSync(HangUpCallRequest req)
        {
            return InternalRequestAsync<HangUpCallResponse>(req, "HangUpCall")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改公司资质申请，只能修改状态为驳回或待审核的申请单。（1、首次使用接口，建议先在云联络中心控制台查看各个资料模板:https://console.cloud.tencent.com/ccc/enterprise/update。2、参数中图片Url建议使用腾讯云Cos存储的临时链接）
        /// </summary>
        /// <param name="req"><see cref="ModifyCompanyApplyRequest"/></param>
        /// <returns><see cref="ModifyCompanyApplyResponse"/></returns>
        public Task<ModifyCompanyApplyResponse> ModifyCompanyApply(ModifyCompanyApplyRequest req)
        {
            return InternalRequestAsync<ModifyCompanyApplyResponse>(req, "ModifyCompanyApply");
        }

        /// <summary>
        /// 修改公司资质申请，只能修改状态为驳回或待审核的申请单。（1、首次使用接口，建议先在云联络中心控制台查看各个资料模板:https://console.cloud.tencent.com/ccc/enterprise/update。2、参数中图片Url建议使用腾讯云Cos存储的临时链接）
        /// </summary>
        /// <param name="req"><see cref="ModifyCompanyApplyRequest"/></param>
        /// <returns><see cref="ModifyCompanyApplyResponse"/></returns>
        public ModifyCompanyApplyResponse ModifyCompanyApplySync(ModifyCompanyApplyRequest req)
        {
            return InternalRequestAsync<ModifyCompanyApplyResponse>(req, "ModifyCompanyApply")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改话机账号(绑定技能组、绑定坐席账号)
        /// </summary>
        /// <param name="req"><see cref="ModifyExtensionRequest"/></param>
        /// <returns><see cref="ModifyExtensionResponse"/></returns>
        public Task<ModifyExtensionResponse> ModifyExtension(ModifyExtensionRequest req)
        {
            return InternalRequestAsync<ModifyExtensionResponse>(req, "ModifyExtension");
        }

        /// <summary>
        /// 修改话机账号(绑定技能组、绑定坐席账号)
        /// </summary>
        /// <param name="req"><see cref="ModifyExtensionRequest"/></param>
        /// <returns><see cref="ModifyExtensionResponse"/></returns>
        public ModifyExtensionResponse ModifyExtensionSync(ModifyExtensionRequest req)
        {
            return InternalRequestAsync<ModifyExtensionResponse>(req, "ModifyExtension")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改客户自携号码审批单
        /// </summary>
        /// <param name="req"><see cref="ModifyOwnNumberApplyRequest"/></param>
        /// <returns><see cref="ModifyOwnNumberApplyResponse"/></returns>
        public Task<ModifyOwnNumberApplyResponse> ModifyOwnNumberApply(ModifyOwnNumberApplyRequest req)
        {
            return InternalRequestAsync<ModifyOwnNumberApplyResponse>(req, "ModifyOwnNumberApply");
        }

        /// <summary>
        /// 修改客户自携号码审批单
        /// </summary>
        /// <param name="req"><see cref="ModifyOwnNumberApplyRequest"/></param>
        /// <returns><see cref="ModifyOwnNumberApplyResponse"/></returns>
        public ModifyOwnNumberApplyResponse ModifyOwnNumberApplySync(ModifyOwnNumberApplyRequest req)
        {
            return InternalRequestAsync<ModifyOwnNumberApplyResponse>(req, "ModifyOwnNumberApply")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改客服账号
        /// </summary>
        /// <param name="req"><see cref="ModifyStaffRequest"/></param>
        /// <returns><see cref="ModifyStaffResponse"/></returns>
        public Task<ModifyStaffResponse> ModifyStaff(ModifyStaffRequest req)
        {
            return InternalRequestAsync<ModifyStaffResponse>(req, "ModifyStaff");
        }

        /// <summary>
        /// 修改客服账号
        /// </summary>
        /// <param name="req"><see cref="ModifyStaffRequest"/></param>
        /// <returns><see cref="ModifyStaffResponse"/></returns>
        public ModifyStaffResponse ModifyStaffSync(ModifyStaffRequest req)
        {
            return InternalRequestAsync<ModifyStaffResponse>(req, "ModifyStaff")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改座席的密码
        /// </summary>
        /// <param name="req"><see cref="ModifyStaffPasswordRequest"/></param>
        /// <returns><see cref="ModifyStaffPasswordResponse"/></returns>
        public Task<ModifyStaffPasswordResponse> ModifyStaffPassword(ModifyStaffPasswordRequest req)
        {
            return InternalRequestAsync<ModifyStaffPasswordResponse>(req, "ModifyStaffPassword");
        }

        /// <summary>
        /// 修改座席的密码
        /// </summary>
        /// <param name="req"><see cref="ModifyStaffPasswordRequest"/></param>
        /// <returns><see cref="ModifyStaffPasswordResponse"/></returns>
        public ModifyStaffPasswordResponse ModifyStaffPasswordSync(ModifyStaffPasswordRequest req)
        {
            return InternalRequestAsync<ModifyStaffPasswordResponse>(req, "ModifyStaffPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于通过 TaskId **暂停一个正在执行的自动外呼任务**。调用该接口后，任务将被临时中断，不再发起新的外呼请求；已发起的通话不受影响。
        /// 暂停后的任务可通过 [恢复暂停的自动外呼任务](https://cloud.tencent.com/document/product/679/125356) 接口继续执行。如需永久终止任务，请参考 [停止自动外呼任务](https://cloud.tencent.com/document/product/679/69192)。
        /// </summary>
        /// <param name="req"><see cref="PauseAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="PauseAutoCalloutTaskResponse"/></returns>
        public Task<PauseAutoCalloutTaskResponse> PauseAutoCalloutTask(PauseAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<PauseAutoCalloutTaskResponse>(req, "PauseAutoCalloutTask");
        }

        /// <summary>
        /// 用于通过 TaskId **暂停一个正在执行的自动外呼任务**。调用该接口后，任务将被临时中断，不再发起新的外呼请求；已发起的通话不受影响。
        /// 暂停后的任务可通过 [恢复暂停的自动外呼任务](https://cloud.tencent.com/document/product/679/125356) 接口继续执行。如需永久终止任务，请参考 [停止自动外呼任务](https://cloud.tencent.com/document/product/679/69192)。
        /// </summary>
        /// <param name="req"><see cref="PauseAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="PauseAutoCalloutTaskResponse"/></returns>
        public PauseAutoCalloutTaskResponse PauseAutoCalloutTaskSync(PauseAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<PauseAutoCalloutTaskResponse>(req, "PauseAutoCalloutTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 暂停预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="PausePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="PausePredictiveDialingCampaignResponse"/></returns>
        public Task<PausePredictiveDialingCampaignResponse> PausePredictiveDialingCampaign(PausePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<PausePredictiveDialingCampaignResponse>(req, "PausePredictiveDialingCampaign");
        }

        /// <summary>
        /// 暂停预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="PausePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="PausePredictiveDialingCampaignResponse"/></returns>
        public PausePredictiveDialingCampaignResponse PausePredictiveDialingCampaignSync(PausePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<PausePredictiveDialingCampaignResponse>(req, "PausePredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对与座席通话中的会话，进行放音
        /// </summary>
        /// <param name="req"><see cref="PlaySoundCallRequest"/></param>
        /// <returns><see cref="PlaySoundCallResponse"/></returns>
        public Task<PlaySoundCallResponse> PlaySoundCall(PlaySoundCallRequest req)
        {
            return InternalRequestAsync<PlaySoundCallResponse>(req, "PlaySoundCall");
        }

        /// <summary>
        /// 对与座席通话中的会话，进行放音
        /// </summary>
        /// <param name="req"><see cref="PlaySoundCallRequest"/></param>
        /// <returns><see cref="PlaySoundCallResponse"/></returns>
        public PlaySoundCallResponse PlaySoundCallSync(PlaySoundCallRequest req)
        {
            return InternalRequestAsync<PlaySoundCallResponse>(req, "PlaySoundCall")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重置话机注册密码
        /// </summary>
        /// <param name="req"><see cref="ResetExtensionPasswordRequest"/></param>
        /// <returns><see cref="ResetExtensionPasswordResponse"/></returns>
        public Task<ResetExtensionPasswordResponse> ResetExtensionPassword(ResetExtensionPasswordRequest req)
        {
            return InternalRequestAsync<ResetExtensionPasswordResponse>(req, "ResetExtensionPassword");
        }

        /// <summary>
        /// 重置话机注册密码
        /// </summary>
        /// <param name="req"><see cref="ResetExtensionPasswordRequest"/></param>
        /// <returns><see cref="ResetExtensionPasswordResponse"/></returns>
        public ResetExtensionPasswordResponse ResetExtensionPasswordSync(ResetExtensionPasswordRequest req)
        {
            return InternalRequestAsync<ResetExtensionPasswordResponse>(req, "ResetExtensionPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 恢复客服上线
        /// </summary>
        /// <param name="req"><see cref="RestoreMemberOnlineRequest"/></param>
        /// <returns><see cref="RestoreMemberOnlineResponse"/></returns>
        public Task<RestoreMemberOnlineResponse> RestoreMemberOnline(RestoreMemberOnlineRequest req)
        {
            return InternalRequestAsync<RestoreMemberOnlineResponse>(req, "RestoreMemberOnline");
        }

        /// <summary>
        /// 恢复客服上线
        /// </summary>
        /// <param name="req"><see cref="RestoreMemberOnlineRequest"/></param>
        /// <returns><see cref="RestoreMemberOnlineResponse"/></returns>
        public RestoreMemberOnlineResponse RestoreMemberOnlineSync(RestoreMemberOnlineRequest req)
        {
            return InternalRequestAsync<RestoreMemberOnlineResponse>(req, "RestoreMemberOnline")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于通过 TaskId **恢复一个已被暂停的自动外呼任务**。该接口适用于在调用 [暂停自动外呼任务](https://cloud.tencent.com/document/product/679/125357) 后，需继续执行剩余外呼计划的场景。调用成功后，任务将从暂停状态恢复，重新发起未完成的外呼请求。
        /// </summary>
        /// <param name="req"><see cref="ResumeAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="ResumeAutoCalloutTaskResponse"/></returns>
        public Task<ResumeAutoCalloutTaskResponse> ResumeAutoCalloutTask(ResumeAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<ResumeAutoCalloutTaskResponse>(req, "ResumeAutoCalloutTask");
        }

        /// <summary>
        /// 用于通过 TaskId **恢复一个已被暂停的自动外呼任务**。该接口适用于在调用 [暂停自动外呼任务](https://cloud.tencent.com/document/product/679/125357) 后，需继续执行剩余外呼计划的场景。调用成功后，任务将从暂停状态恢复，重新发起未完成的外呼请求。
        /// </summary>
        /// <param name="req"><see cref="ResumeAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="ResumeAutoCalloutTaskResponse"/></returns>
        public ResumeAutoCalloutTaskResponse ResumeAutoCalloutTaskSync(ResumeAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<ResumeAutoCalloutTaskResponse>(req, "ResumeAutoCalloutTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 恢复预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="ResumePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="ResumePredictiveDialingCampaignResponse"/></returns>
        public Task<ResumePredictiveDialingCampaignResponse> ResumePredictiveDialingCampaign(ResumePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<ResumePredictiveDialingCampaignResponse>(req, "ResumePredictiveDialingCampaign");
        }

        /// <summary>
        /// 恢复预测式外呼任务
        /// </summary>
        /// <param name="req"><see cref="ResumePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="ResumePredictiveDialingCampaignResponse"/></returns>
        public ResumePredictiveDialingCampaignResponse ResumePredictiveDialingCampaignSync(ResumePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<ResumePredictiveDialingCampaignResponse>(req, "ResumePredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 设置 staff 状态
        /// </summary>
        /// <param name="req"><see cref="SetStaffStatusRequest"/></param>
        /// <returns><see cref="SetStaffStatusResponse"/></returns>
        public Task<SetStaffStatusResponse> SetStaffStatus(SetStaffStatusRequest req)
        {
            return InternalRequestAsync<SetStaffStatusResponse>(req, "SetStaffStatus");
        }

        /// <summary>
        /// 设置 staff 状态
        /// </summary>
        /// <param name="req"><see cref="SetStaffStatusRequest"/></param>
        /// <returns><see cref="SetStaffStatusResponse"/></returns>
        public SetStaffStatusResponse SetStaffStatusSync(SetStaffStatusRequest req)
        {
            return InternalRequestAsync<SetStaffStatusResponse>(req, "SetStaffStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止自动外呼任务
        /// </summary>
        /// <param name="req"><see cref="StopAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="StopAutoCalloutTaskResponse"/></returns>
        public Task<StopAutoCalloutTaskResponse> StopAutoCalloutTask(StopAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<StopAutoCalloutTaskResponse>(req, "StopAutoCalloutTask");
        }

        /// <summary>
        /// 停止自动外呼任务
        /// </summary>
        /// <param name="req"><see cref="StopAutoCalloutTaskRequest"/></param>
        /// <returns><see cref="StopAutoCalloutTaskResponse"/></returns>
        public StopAutoCalloutTaskResponse StopAutoCalloutTaskSync(StopAutoCalloutTaskRequest req)
        {
            return InternalRequestAsync<StopAutoCalloutTaskResponse>(req, "StopAutoCalloutTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 特定场景下讲会话转接到人工坐席
        /// </summary>
        /// <param name="req"><see cref="TransferToManualRequest"/></param>
        /// <returns><see cref="TransferToManualResponse"/></returns>
        public Task<TransferToManualResponse> TransferToManual(TransferToManualRequest req)
        {
            return InternalRequestAsync<TransferToManualResponse>(req, "TransferToManual");
        }

        /// <summary>
        /// 特定场景下讲会话转接到人工坐席
        /// </summary>
        /// <param name="req"><see cref="TransferToManualRequest"/></param>
        /// <returns><see cref="TransferToManualResponse"/></returns>
        public TransferToManualResponse TransferToManualSync(TransferToManualRequest req)
        {
            return InternalRequestAsync<TransferToManualResponse>(req, "TransferToManual")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解绑号码外呼技能组
        /// </summary>
        /// <param name="req"><see cref="UnbindNumberCallOutSkillGroupRequest"/></param>
        /// <returns><see cref="UnbindNumberCallOutSkillGroupResponse"/></returns>
        public Task<UnbindNumberCallOutSkillGroupResponse> UnbindNumberCallOutSkillGroup(UnbindNumberCallOutSkillGroupRequest req)
        {
            return InternalRequestAsync<UnbindNumberCallOutSkillGroupResponse>(req, "UnbindNumberCallOutSkillGroup");
        }

        /// <summary>
        /// 解绑号码外呼技能组
        /// </summary>
        /// <param name="req"><see cref="UnbindNumberCallOutSkillGroupRequest"/></param>
        /// <returns><see cref="UnbindNumberCallOutSkillGroupResponse"/></returns>
        public UnbindNumberCallOutSkillGroupResponse UnbindNumberCallOutSkillGroupSync(UnbindNumberCallOutSkillGroupRequest req)
        {
            return InternalRequestAsync<UnbindNumberCallOutSkillGroupResponse>(req, "UnbindNumberCallOutSkillGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解绑坐席所属技能组
        /// </summary>
        /// <param name="req"><see cref="UnbindStaffSkillGroupListRequest"/></param>
        /// <returns><see cref="UnbindStaffSkillGroupListResponse"/></returns>
        public Task<UnbindStaffSkillGroupListResponse> UnbindStaffSkillGroupList(UnbindStaffSkillGroupListRequest req)
        {
            return InternalRequestAsync<UnbindStaffSkillGroupListResponse>(req, "UnbindStaffSkillGroupList");
        }

        /// <summary>
        /// 解绑坐席所属技能组
        /// </summary>
        /// <param name="req"><see cref="UnbindStaffSkillGroupListRequest"/></param>
        /// <returns><see cref="UnbindStaffSkillGroupListResponse"/></returns>
        public UnbindStaffSkillGroupListResponse UnbindStaffSkillGroupListSync(UnbindStaffSkillGroupListRequest req)
        {
            return InternalRequestAsync<UnbindStaffSkillGroupListResponse>(req, "UnbindStaffSkillGroupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新技能组
        /// </summary>
        /// <param name="req"><see cref="UpdateCCCSkillGroupRequest"/></param>
        /// <returns><see cref="UpdateCCCSkillGroupResponse"/></returns>
        public Task<UpdateCCCSkillGroupResponse> UpdateCCCSkillGroup(UpdateCCCSkillGroupRequest req)
        {
            return InternalRequestAsync<UpdateCCCSkillGroupResponse>(req, "UpdateCCCSkillGroup");
        }

        /// <summary>
        /// 更新技能组
        /// </summary>
        /// <param name="req"><see cref="UpdateCCCSkillGroupRequest"/></param>
        /// <returns><see cref="UpdateCCCSkillGroupResponse"/></returns>
        public UpdateCCCSkillGroupResponse UpdateCCCSkillGroupSync(UpdateCCCSkillGroupRequest req)
        {
            return InternalRequestAsync<UpdateCCCSkillGroupResponse>(req, "UpdateCCCSkillGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 任务未启动前，更新预测式外呼任务。
        /// </summary>
        /// <param name="req"><see cref="UpdatePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="UpdatePredictiveDialingCampaignResponse"/></returns>
        public Task<UpdatePredictiveDialingCampaignResponse> UpdatePredictiveDialingCampaign(UpdatePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<UpdatePredictiveDialingCampaignResponse>(req, "UpdatePredictiveDialingCampaign");
        }

        /// <summary>
        /// 任务未启动前，更新预测式外呼任务。
        /// </summary>
        /// <param name="req"><see cref="UpdatePredictiveDialingCampaignRequest"/></param>
        /// <returns><see cref="UpdatePredictiveDialingCampaignResponse"/></returns>
        public UpdatePredictiveDialingCampaignResponse UpdatePredictiveDialingCampaignSync(UpdatePredictiveDialingCampaignRequest req)
        {
            return InternalRequestAsync<UpdatePredictiveDialingCampaignResponse>(req, "UpdatePredictiveDialingCampaign")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 上传IVR中使用的音频文件，每日上传文件限制50个。（参数中音频文件Url建议使用腾讯云Cos存储的临时链接）
        /// </summary>
        /// <param name="req"><see cref="UploadIvrAudioRequest"/></param>
        /// <returns><see cref="UploadIvrAudioResponse"/></returns>
        public Task<UploadIvrAudioResponse> UploadIvrAudio(UploadIvrAudioRequest req)
        {
            return InternalRequestAsync<UploadIvrAudioResponse>(req, "UploadIvrAudio");
        }

        /// <summary>
        /// 上传IVR中使用的音频文件，每日上传文件限制50个。（参数中音频文件Url建议使用腾讯云Cos存储的临时链接）
        /// </summary>
        /// <param name="req"><see cref="UploadIvrAudioRequest"/></param>
        /// <returns><see cref="UploadIvrAudioResponse"/></returns>
        public UploadIvrAudioResponse UploadIvrAudioSync(UploadIvrAudioRequest req)
        {
            return InternalRequestAsync<UploadIvrAudioResponse>(req, "UploadIvrAudio")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
