/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class ChannelBillUsageDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>合同流程ID，为32位字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowId")]
        public string FlowId{ get; set; }

        /// <summary>
        /// <p>合同经办人名称<br>如果有多个经办人用分号隔开。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorName")]
        public string OperatorName{ get; set; }

        /// <summary>
        /// <p>发起方组织机构名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateOrganizationName")]
        public string CreateOrganizationName{ get; set; }

        /// <summary>
        /// <p>合同流程的名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowName")]
        public string FlowName{ get; set; }

        /// <summary>
        /// <p>合同流程当前的签署状态, 会存在下列的状态值</p><ul><li>**INIT**: 合同创建</li><li>**PART**: 合同签署中(至少有一个签署方已经签署)</li><li>**REJECT**: 合同拒签</li><li>**ALL**: 合同签署完成</li><li>**DEADLINE**: 合同流签(合同过期)</li><li>**CANCEL**: 合同撤回</li><li>**RELIEVED**: 解除协议（已解除）</li><li>**WILLEXPIRE**: 合同即将过期</li><li>**EXCEPTION**: 合同异常</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowStatus")]
        public string FlowStatus{ get; set; }

        /// <summary>
        /// <p>查询的套餐类型<br>对应关系如下:</p><ul><li>**CloudEnterprise**: 企业版合同</li><li>**SingleSignature**: 单方签章</li><li>**NoAuthSign**: 形式签</li><li>**AutoSign**: 单据处方自动签</li><li>**CloudProve**: 签署报告</li><li>**VerificationReport**: 公证处核验报告</li><li>**CloudOnlineSign**: 腾讯会议在线签约</li><li>**ChannelWeCard**: 微工卡</li><li>**ZhiXinChain**: 区块链存证服务</li><li>**SignFlow**: 合同套餐</li><li>**SignFace**: 签署意愿（人脸识别）</li><li>**SignSMS**: 签署意愿（短信）</li><li>**FlowNotify**: 短信通知</li><li>**VideoSign**: 视频签署</li><li>**AuthShuangLu**: 人脸视频双录</li><li>**AuthShuangLuHyV1**: 视频双录V1</li><li>**AuthShuangLuHyV2**: 视频双录V2</li><li>**SignPassword**: 签署意愿（密码）</li><li>**PersonalEssAuth**: 签署人实名（腾讯电子签认证）</li><li>**PersonalEssAuthFace**: 个人认证（人脸识别）</li><li>**PersonalEssAuthFaceHyV1**: 人脸核验V1</li><li>**PersonalEssAuthFaceHyV2**: 人脸核验V2</li><li>**PersonalEssAuthOperator**: 个人认证（运营商三要素）</li><li>**PersonalThirdAuth**: 签署人实名（信任第三方认证）</li><li>**OrgEssAuth**: 签署企业实名</li><li>**AuthService**: 企业工商信息查询</li><li>**AIComparison**: 智能合同对比</li><li>**AIExtraction**: 智能合同提取</li><li>**AIReview**: 智能风险审查</li><li>**FlowPreview**: 合同预览</li><li>**FlowCancel**: 合同撤销</li><li>**ChannelAccount**: 子客企业账号</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>合同使用量<br>注: <code>如果消耗类型是撤销返还，此值为负值代表返还的合同数量</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseCount")]
        public long? UseCount{ get; set; }

        /// <summary>
        /// <p>消耗的时间戳，格式为Unix标准时间戳（秒）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostTime")]
        public long? CostTime{ get; set; }

        /// <summary>
        /// <p>消耗的套餐名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaName")]
        public string QuotaName{ get; set; }

        /// <summary>
        /// <p>消耗类型<br><strong>1</strong>.扣费<br><strong>2</strong>.撤销返还</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostType")]
        public long? CostType{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FlowId", this.FlowId);
            this.SetParamSimple(map, prefix + "OperatorName", this.OperatorName);
            this.SetParamSimple(map, prefix + "CreateOrganizationName", this.CreateOrganizationName);
            this.SetParamSimple(map, prefix + "FlowName", this.FlowName);
            this.SetParamSimple(map, prefix + "FlowStatus", this.FlowStatus);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "UseCount", this.UseCount);
            this.SetParamSimple(map, prefix + "CostTime", this.CostTime);
            this.SetParamSimple(map, prefix + "QuotaName", this.QuotaName);
            this.SetParamSimple(map, prefix + "CostType", this.CostType);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

