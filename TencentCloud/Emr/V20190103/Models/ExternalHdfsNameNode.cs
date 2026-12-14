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

    public class ExternalHdfsNameNode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>namenode名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>rpc地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RpcAddress")]
        public string RpcAddress{ get; set; }

        /// <summary>
        /// <p>http地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpAddress")]
        public string HttpAddress{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RpcAddress", this.RpcAddress);
            this.SetParamSimple(map, prefix + "HttpAddress", this.HttpAddress);
        }
    }
}

