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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class TemplateLimit : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 参数模板IP地址成员配额。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateMemberLimit")]
        public ulong? AddressTemplateMemberLimit{ get; set; }

        /// <summary>
        /// 参数模板IP地址组成员配额。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateGroupMemberLimit")]
        public ulong? AddressTemplateGroupMemberLimit{ get; set; }

        /// <summary>
        /// 参数模板I协议端口成员配额。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateMemberLimit")]
        public ulong? ServiceTemplateMemberLimit{ get; set; }

        /// <summary>
        /// 参数模板协议端口组成员配额。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateGroupMemberLimit")]
        public ulong? ServiceTemplateGroupMemberLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddressTemplateMemberLimit", this.AddressTemplateMemberLimit);
            this.SetParamSimple(map, prefix + "AddressTemplateGroupMemberLimit", this.AddressTemplateGroupMemberLimit);
            this.SetParamSimple(map, prefix + "ServiceTemplateMemberLimit", this.ServiceTemplateMemberLimit);
            this.SetParamSimple(map, prefix + "ServiceTemplateGroupMemberLimit", this.ServiceTemplateGroupMemberLimit);
        }
    }
}

