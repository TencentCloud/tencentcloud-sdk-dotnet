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

namespace TencentCloud.Mqtt.V20240516.Models
{
    using System.Collections.Generic;

    public class DescribeCaCertificateResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>创建时间，毫秒级时间戳 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public long? CreatedTime{ get; set; }

        /// <summary>
        /// <p>上次更新时间，毫秒级时间戳 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>失效日期，毫秒级时间戳 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotAfterTime")]
        public long? NotAfterTime{ get; set; }

        /// <summary>
        /// <p>上次激活时间，毫秒级时间戳 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastActivationTime")]
        public long? LastActivationTime{ get; set; }

        /// <summary>
        /// <p>上次吊销时间，毫秒级时间戳 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastInactivationTime")]
        public long? LastInactivationTime{ get; set; }

        /// <summary>
        /// <p>CA证书状态<br> ACTIVE：激活<br>INACTIVE：未激活</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>CA证书ID号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaSn")]
        public string CaSn{ get; set; }

        /// <summary>
        /// <p>证书的CN（Common Name），证书中用于标识主体的名称，通常是域名或组织名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaCn")]
        public string CaCn{ get; set; }

        /// <summary>
        /// <p>证书内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaCertificate")]
        public string CaCertificate{ get; set; }

        /// <summary>
        /// <p>证书格式，当仅支持PEM格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// <p>Ca证书颁发者CN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaIssuerCn")]
        public string CaIssuerCn{ get; set; }

        /// <summary>
        /// <p>生效开始时间，毫秒级时间戳 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotBeforeTime")]
        public long? NotBeforeTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "NotAfterTime", this.NotAfterTime);
            this.SetParamSimple(map, prefix + "LastActivationTime", this.LastActivationTime);
            this.SetParamSimple(map, prefix + "LastInactivationTime", this.LastInactivationTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CaSn", this.CaSn);
            this.SetParamSimple(map, prefix + "CaCn", this.CaCn);
            this.SetParamSimple(map, prefix + "CaCertificate", this.CaCertificate);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "CaIssuerCn", this.CaIssuerCn);
            this.SetParamSimple(map, prefix + "NotBeforeTime", this.NotBeforeTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

