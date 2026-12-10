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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class DescribeAccessCertsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>访问凭证描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertDesc")]
        public string CertDesc{ get; set; }

        /// <summary>
        /// <p>访问凭证ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertIds")]
        public string[] CertIds{ get; set; }

        /// <summary>
        /// <p>起始位置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertDesc", this.CertDesc);
            this.SetParamArraySimple(map, prefix + "CertIds.", this.CertIds);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

