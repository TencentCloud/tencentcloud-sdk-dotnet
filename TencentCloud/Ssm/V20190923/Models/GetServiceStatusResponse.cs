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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class GetServiceStatusResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>true表示服务已开通，false 表示服务尚未开通。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceEnabled")]
        public bool? ServiceEnabled{ get; set; }

        /// <summary>
        /// <p>服务不可用类型： 0-未购买，1-正常， 2-欠费停服， 3-资源释放。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvalidType")]
        public long? InvalidType{ get; set; }

        /// <summary>
        /// <p>true表示用户已经可以使用密钥安全托管功能，<br>false表示用户暂时不能使用密钥安全托管功能。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyEscrowEnabled")]
        public bool? AccessKeyEscrowEnabled{ get; set; }

        /// <summary>
        /// <p>过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>计算性能限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QPSLimit")]
        public long? QPSLimit{ get; set; }

        /// <summary>
        /// <p>凭据个数限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretLimit")]
        public long? SecretLimit{ get; set; }

        /// <summary>
        /// <p>付费模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayModel")]
        public string PayModel{ get; set; }

        /// <summary>
        /// <p>自动续费标识，0:手动续费 1:自动续费 2:到期不续</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// <p>资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>已托管凭据个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>预付费购买 SSM 资源的地域 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public long? ResourceRegion{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceEnabled", this.ServiceEnabled);
            this.SetParamSimple(map, prefix + "InvalidType", this.InvalidType);
            this.SetParamSimple(map, prefix + "AccessKeyEscrowEnabled", this.AccessKeyEscrowEnabled);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "QPSLimit", this.QPSLimit);
            this.SetParamSimple(map, prefix + "SecretLimit", this.SecretLimit);
            this.SetParamSimple(map, prefix + "PayModel", this.PayModel);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

