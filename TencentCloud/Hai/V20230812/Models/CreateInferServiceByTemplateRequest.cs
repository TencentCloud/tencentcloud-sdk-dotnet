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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class CreateInferServiceByTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模版ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>服务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>副本数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// <p>付费方式：POSTPAID_BY_HOUR 按量后付费，PREPAID_BY_MONTH 包年包月，SPOT 竞价售卖（竞价需先调用 BidSpotInferService 对套餐出价）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceChargeType")]
        public string ServiceChargeType{ get; set; }

        /// <summary>
        /// <p>描述了服务的超参数配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HyperParam")]
        public HyperParam HyperParam{ get; set; }

        /// <summary>
        /// <p>网络设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkSetting")]
        public NetworkSetting NetworkSetting{ get; set; }

        /// <summary>
        /// <p>推理服务安全类型</p><p>枚举值：</p><ul><li>STANDARD： 标准推理服务</li><li>CONFIDENTIAL： 可信推理服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityType")]
        public string SecurityType{ get; set; }

        /// <summary>
        /// <p>包年包月参数(ServiceChargeType为包月时必填)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceChargePrepaid")]
        public ServiceChargePrepaid ServiceChargePrepaid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamSimple(map, prefix + "ServiceChargeType", this.ServiceChargeType);
            this.SetParamObj(map, prefix + "HyperParam.", this.HyperParam);
            this.SetParamObj(map, prefix + "NetworkSetting.", this.NetworkSetting);
            this.SetParamSimple(map, prefix + "SecurityType", this.SecurityType);
            this.SetParamObj(map, prefix + "ServiceChargePrepaid.", this.ServiceChargePrepaid);
        }
    }
}

