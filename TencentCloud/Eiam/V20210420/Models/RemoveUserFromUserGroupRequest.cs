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

namespace TencentCloud.Eiam.V20210420.Models
{
    using System.Collections.Generic;

    public class RemoveUserFromUserGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 要加入用户组的用户ID列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserIds")]
        public string[] UserIds{ get; set; }

        /// <summary>
        /// 用户组ID，是用户组的全局唯一标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroupId")]
        public string UserGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "UserIds.", this.UserIds);
            this.SetParamSimple(map, prefix + "UserGroupId", this.UserGroupId);
        }
    }
}

