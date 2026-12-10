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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class CreateInternalEndpointDnsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// tcr实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 私有网络id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// tcr内网访问链路ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EniLBIp")]
        public string EniLBIp{ get; set; }

        /// <summary>
        /// true：为默认域名，公网域名一致
        /// false: 使用vpc域名
        /// 默认为vpc域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsePublicDomain")]
        public bool? UsePublicDomain{ get; set; }

        /// <summary>
        /// 解析地域，需要保证和vpc处于同一地域，如果不填则默认为主实例地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 请求的地域ID，用于实例复制地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public ulong? RegionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "EniLBIp", this.EniLBIp);
            this.SetParamSimple(map, prefix + "UsePublicDomain", this.UsePublicDomain);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
        }
    }
}

