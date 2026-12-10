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

namespace TencentCloud.Redis.V20180412.Models
{
    using System.Collections.Generic;

    public class SecurityGroupDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// 创建安全组的时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 安全组 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupId")]
        public string SecurityGroupId{ get; set; }

        /// <summary>
        /// 安全组名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupName")]
        public string SecurityGroupName{ get; set; }

        /// <summary>
        /// 安全组标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupRemark")]
        public string SecurityGroupRemark{ get; set; }

        /// <summary>
        /// 安全组入站规则，即控制访问数据库的来源。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InboundRule")]
        public SecurityGroupsInboundAndOutbound[] InboundRule{ get; set; }

        /// <summary>
        /// 安全组出站规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutboundRule")]
        public SecurityGroupsInboundAndOutbound[] OutboundRule{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "SecurityGroupId", this.SecurityGroupId);
            this.SetParamSimple(map, prefix + "SecurityGroupName", this.SecurityGroupName);
            this.SetParamSimple(map, prefix + "SecurityGroupRemark", this.SecurityGroupRemark);
            this.SetParamArrayObj(map, prefix + "InboundRule.", this.InboundRule);
            this.SetParamArrayObj(map, prefix + "OutboundRule.", this.OutboundRule);
        }
    }
}

