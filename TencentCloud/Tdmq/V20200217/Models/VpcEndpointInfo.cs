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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class VpcEndpointInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>vpc的id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>vpc接入点信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcEndpoint")]
        public string VpcEndpoint{ get; set; }

        /// <summary>
        /// <p>vpc接入点状态 OFF/ON/CREATING/DELETING</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcDataStreamEndpointStatus")]
        public string VpcDataStreamEndpointStatus{ get; set; }

        /// <summary>
        /// <p>TLS加密的数据流接入点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcTlsEndpoint")]
        public string VpcTlsEndpoint{ get; set; }

        /// <summary>
        /// <p>VPC 接入点操作失败的错误信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcErrorMessage")]
        public string VpcErrorMessage{ get; set; }

        /// <summary>
        /// <p>接入点ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>vpc Stream接入点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcStreamEndpoint")]
        public string VpcStreamEndpoint{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "VpcEndpoint", this.VpcEndpoint);
            this.SetParamSimple(map, prefix + "VpcDataStreamEndpointStatus", this.VpcDataStreamEndpointStatus);
            this.SetParamSimple(map, prefix + "VpcTlsEndpoint", this.VpcTlsEndpoint);
            this.SetParamSimple(map, prefix + "VpcErrorMessage", this.VpcErrorMessage);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "VpcStreamEndpoint", this.VpcStreamEndpoint);
        }
    }
}

