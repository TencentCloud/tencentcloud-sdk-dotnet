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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ModelEndpointView : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>推理服务 ID。网关默认创建的 id 与模型 id 相同；控制台自定义推理服务以 ep- 开头。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointId")]
        public string EndpointId{ get; set; }

        /// <summary>
        /// <p>推理服务名称。未激活时与 ModelId 相同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointName")]
        public string EndpointName{ get; set; }

        /// <summary>
        /// <p>模型 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>模型id别名列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraModelIds")]
        public string[] ExtraModelIds{ get; set; }

        /// <summary>
        /// <p>模型名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>状态。取值：ACTIVE（运行中）、INACTIVE（已停止）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>模型状态</p><p>枚举值：</p><ul><li>online： 在线</li><li>pre-offline： 预下线</li><li>discontinued： 停止新购</li><li>maintenance： 维护中</li><li>offline： 下线</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelStatus")]
        public string ModelStatus{ get; set; }

        /// <summary>
        /// <p>模型计费单位（模型维度属性，区别于计费方式 ChargeType）。取值：TOKEN（词元）、COUNT（次）、CREDIT（积分）、PICTURE（张）。未激活时为空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelChargeUnit")]
        public string ModelChargeUnit{ get; set; }

        /// <summary>
        /// <p>服务类型。固定为 TEXT_GENERATION（文本生成）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>计费方式。取值：FREE（免费体验）、TOKEN（按 Token 计费）。未激活时为空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>是否已开启后付费。true 表示已开启，false 表示未开启。未激活时为 false。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PaymentEnabled")]
        public bool? PaymentEnabled{ get; set; }

        /// <summary>
        /// <p>计费详情信息，JSON 格式字符串，包含免费额度用量等信息。未激活时为空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeDetail")]
        public string ChargeDetail{ get; set; }

        /// <summary>
        /// <p>停止原因。当状态为 INACTIVE 时返回。取值：FREE_QUOTA_EXHAUSTED（免费额度已用尽）、NO_FREE_PACKAGE（无可用免费包）、INSUFFICIENT_BALANCE（余额不足）、BILLING_ISOLATED（账户欠费隔离）、INTERNAL_ERROR（内部错误）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopReason")]
        public string StopReason{ get; set; }

        /// <summary>
        /// <p>推理服务的 rpm 限制，没设置就按模型维度 rpm 限制展示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RPM")]
        public long? RPM{ get; set; }

        /// <summary>
        /// <p>推理服务的tpm 限制，没设置就按模型维度 tpm 限制展示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPM")]
        public long? TPM{ get; set; }

        /// <summary>
        /// <p>模型图标。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelImage")]
        public ModelImage ModelImage{ get; set; }

        /// <summary>
        /// <p>模型下线时间，Status=pre-offline 时，会配置模型下线时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineAt")]
        public string OfflineAt{ get; set; }

        /// <summary>
        /// <p>停止新购时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscontinuedAt")]
        public string DiscontinuedAt{ get; set; }

        /// <summary>
        /// <p>是否参与夜间折扣。true 表示该接入点参与夜间时段折扣计费，false 表示不参与。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NightDiscountEnabled")]
        public bool? NightDiscountEnabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndpointId", this.EndpointId);
            this.SetParamSimple(map, prefix + "EndpointName", this.EndpointName);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamArraySimple(map, prefix + "ExtraModelIds.", this.ExtraModelIds);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ModelStatus", this.ModelStatus);
            this.SetParamSimple(map, prefix + "ModelChargeUnit", this.ModelChargeUnit);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "PaymentEnabled", this.PaymentEnabled);
            this.SetParamSimple(map, prefix + "ChargeDetail", this.ChargeDetail);
            this.SetParamSimple(map, prefix + "StopReason", this.StopReason);
            this.SetParamSimple(map, prefix + "RPM", this.RPM);
            this.SetParamSimple(map, prefix + "TPM", this.TPM);
            this.SetParamObj(map, prefix + "ModelImage.", this.ModelImage);
            this.SetParamSimple(map, prefix + "OfflineAt", this.OfflineAt);
            this.SetParamSimple(map, prefix + "DiscontinuedAt", this.DiscontinuedAt);
            this.SetParamSimple(map, prefix + "NightDiscountEnabled", this.NightDiscountEnabled);
        }
    }
}

