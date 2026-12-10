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

namespace TencentCloud.Ses.V20201002.Models
{
    using System.Collections.Generic;

    public class GetEmailIdentityResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>验证类型。固定值：DOMAIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityType")]
        public string IdentityType{ get; set; }

        /// <summary>
        /// <p>是否已通过验证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifiedForSendingStatus")]
        public bool? VerifiedForSendingStatus{ get; set; }

        /// <summary>
        /// <p>DNS配置详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attributes")]
        public DNSAttributes[] Attributes{ get; set; }

        /// <summary>
        /// <p>dkim密钥长度</p><p>枚举值：</p><ul><li>0： 1024</li><li>1： 2048</li><li>2： both</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DKIMOption")]
        public ulong? DKIMOption{ get; set; }

        /// <summary>
        /// <p>tag 标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public TagList[] TagList{ get; set; }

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
            this.SetParamSimple(map, prefix + "IdentityType", this.IdentityType);
            this.SetParamSimple(map, prefix + "VerifiedForSendingStatus", this.VerifiedForSendingStatus);
            this.SetParamArrayObj(map, prefix + "Attributes.", this.Attributes);
            this.SetParamSimple(map, prefix + "DKIMOption", this.DKIMOption);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

