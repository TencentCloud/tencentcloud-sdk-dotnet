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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class BindDeviceAccountKubeconfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>容器账号Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>容器账号凭据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kubeconfig")]
        public string Kubeconfig{ get; set; }

        /// <summary>
        /// <p>托管维度（未使用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManageDimension")]
        public ulong? ManageDimension{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Kubeconfig", this.Kubeconfig);
            this.SetParamSimple(map, prefix + "ManageDimension", this.ManageDimension);
        }
    }
}

