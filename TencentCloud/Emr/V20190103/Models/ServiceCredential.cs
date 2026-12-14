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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class ServiceCredential : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Service")]
        public string Service{ get; set; }

        /// <summary>
        /// <p>principal名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Principal")]
        public string Principal{ get; set; }

        /// <summary>
        /// <p>keytab的下载地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyTabUrl")]
        public string KeyTabUrl{ get; set; }

        /// <summary>
        /// <p>下载文件的md5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyTabMd5")]
        public string KeyTabMd5{ get; set; }

        /// <summary>
        /// <p>服务的principal</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpPrincipal")]
        public string HttpPrincipal{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Service", this.Service);
            this.SetParamSimple(map, prefix + "Principal", this.Principal);
            this.SetParamSimple(map, prefix + "KeyTabUrl", this.KeyTabUrl);
            this.SetParamSimple(map, prefix + "KeyTabMd5", this.KeyTabMd5);
            this.SetParamSimple(map, prefix + "HttpPrincipal", this.HttpPrincipal);
        }
    }
}

