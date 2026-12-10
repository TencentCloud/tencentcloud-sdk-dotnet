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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class AddTeamMemberRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 平台 Id，指定访问的平台。关于平台概念，请参见文档 [平台](https://cloud.tencent.com/document/product/1156/43767)。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// 团队 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamId")]
        public string TeamId{ get; set; }

        /// <summary>
        /// 要添加的成员列表，一次最多添加30个成员。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamMembers")]
        public AddMemberInfo[] TeamMembers{ get; set; }

        /// <summary>
        /// 操作者。如不填，默认为 `cmeid_system`，表示平台管理员操作，可以向任意团队中添加成员。如果指定操作者，则操作者必须为管理员或者团队所有者。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "TeamId", this.TeamId);
            this.SetParamArrayObj(map, prefix + "TeamMembers.", this.TeamMembers);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
        }
    }
}

