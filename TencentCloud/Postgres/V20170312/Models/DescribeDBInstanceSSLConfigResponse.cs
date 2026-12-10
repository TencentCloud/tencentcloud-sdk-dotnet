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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeDBInstanceSSLConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>true 代表开通 ，false 代表未开通</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLEnabled")]
        public bool? SSLEnabled{ get; set; }

        /// <summary>
        /// <p>云端根证书下载链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CAUrl")]
        public string CAUrl{ get; set; }

        /// <summary>
        /// <p>服务器证书中配置的内网或外网连接地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectAddress")]
        public string ConnectAddress{ get; set; }

        /// <summary>
        /// <p>CA证书公钥，仅云盘版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CACert")]
        public string CACert{ get; set; }

        /// <summary>
        /// <p>JKS公钥，仅云盘版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CAJKS")]
        public string CAJKS{ get; set; }

        /// <summary>
        /// <p>CAP7B公钥，仅云盘版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CAP7B")]
        public string CAP7B{ get; set; }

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
            this.SetParamSimple(map, prefix + "SSLEnabled", this.SSLEnabled);
            this.SetParamSimple(map, prefix + "CAUrl", this.CAUrl);
            this.SetParamSimple(map, prefix + "ConnectAddress", this.ConnectAddress);
            this.SetParamSimple(map, prefix + "CACert", this.CACert);
            this.SetParamSimple(map, prefix + "CAJKS", this.CAJKS);
            this.SetParamSimple(map, prefix + "CAP7B", this.CAP7B);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

