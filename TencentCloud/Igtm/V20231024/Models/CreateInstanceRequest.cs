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

namespace TencentCloud.Igtm.V20231024.Models
{
    using System.Collections.Generic;

    public class CreateInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 业务域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// CUSTOM: 自定义接入域名
        /// SYSTEM: 系统接入域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// 解析生效时间	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalTtl")]
        public ulong? GlobalTtl{ get; set; }

        /// <summary>
        /// 套餐类型
        /// FREE: 免费版
        /// STANDARD：标准版
        /// ULTIMATE：旗舰版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageType")]
        public string PackageType{ get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 接入主域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessDomain")]
        public string AccessDomain{ get; set; }

        /// <summary>
        /// 接入子域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessSubDomain")]
        public string AccessSubDomain{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 套餐资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "GlobalTtl", this.GlobalTtl);
            this.SetParamSimple(map, prefix + "PackageType", this.PackageType);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AccessDomain", this.AccessDomain);
            this.SetParamSimple(map, prefix + "AccessSubDomain", this.AccessSubDomain);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
        }
    }
}

