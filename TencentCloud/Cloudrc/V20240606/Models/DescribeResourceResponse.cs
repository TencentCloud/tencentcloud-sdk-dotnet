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

namespace TencentCloud.Cloudrc.V20240606.Models
{
    using System.Collections.Generic;

    public class DescribeResourceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>资源别名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceAlias")]
        public string ResourceAlias{ get; set; }

        /// <summary>
        /// <p>uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public long? Uin{ get; set; }

        /// <summary>
        /// <p>资源类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>地域编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionCode")]
        public string RegionCode{ get; set; }

        /// <summary>
        /// <p>可用区编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneCode")]
        public string ZoneCode{ get; set; }

        /// <summary>
        /// <p>付费类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// <p>资源创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>资源过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>内网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddress")]
        public string[] PrivateIpAddress{ get; set; }

        /// <summary>
        /// <p>外网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpAddress")]
        public string[] PublicIpAddress{ get; set; }

        /// <summary>
        /// <p>资源属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public string Properties{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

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
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceAlias", this.ResourceAlias);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "RegionCode", this.RegionCode);
            this.SetParamSimple(map, prefix + "ZoneCode", this.ZoneCode);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamArraySimple(map, prefix + "PrivateIpAddress.", this.PrivateIpAddress);
            this.SetParamArraySimple(map, prefix + "PublicIpAddress.", this.PublicIpAddress);
            this.SetParamSimple(map, prefix + "Properties", this.Properties);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

