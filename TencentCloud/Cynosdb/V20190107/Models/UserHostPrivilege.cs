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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class UserHostPrivilege : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>授权用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbUserName")]
        public string DbUserName{ get; set; }

        /// <summary>
        /// <p>客户端ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbHost")]
        public string DbHost{ get; set; }

        /// <summary>
        /// <p>用户权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbPrivilege")]
        public string DbPrivilege{ get; set; }

        /// <summary>
        /// <p>权限明细列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegeList")]
        public string[] PrivilegeList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DbUserName", this.DbUserName);
            this.SetParamSimple(map, prefix + "DbHost", this.DbHost);
            this.SetParamSimple(map, prefix + "DbPrivilege", this.DbPrivilege);
            this.SetParamArraySimple(map, prefix + "PrivilegeList.", this.PrivilegeList);
        }
    }
}

