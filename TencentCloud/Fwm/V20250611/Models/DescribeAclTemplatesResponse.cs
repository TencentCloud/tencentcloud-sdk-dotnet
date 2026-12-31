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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class DescribeAclTemplatesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>总记录数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>共享地址模板列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclTemplates")]
        public AclTemplateInfo[] AclTemplates{ get; set; }

        /// <summary>
        /// <p>模板名称列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameList")]
        public string[] NameList{ get; set; }

        /// <summary>
        /// <p>ip模板个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpTemplateCount")]
        public long? IpTemplateCount{ get; set; }

        /// <summary>
        /// <p>域名模板个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainTemplateCount")]
        public long? DomainTemplateCount{ get; set; }

        /// <summary>
        /// <p>端口模板个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortTemplateCount")]
        public long? PortTemplateCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "AclTemplates.", this.AclTemplates);
            this.SetParamArraySimple(map, prefix + "NameList.", this.NameList);
            this.SetParamSimple(map, prefix + "IpTemplateCount", this.IpTemplateCount);
            this.SetParamSimple(map, prefix + "DomainTemplateCount", this.DomainTemplateCount);
            this.SetParamSimple(map, prefix + "PortTemplateCount", this.PortTemplateCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

