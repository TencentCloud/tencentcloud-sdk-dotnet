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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CosBucketAccessWay : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 可访问方式：
        /// specify 指定用户
        /// anonymous 可匿名访问
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// 用户数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessUserCount")]
        public long? AccessUserCount{ get; set; }

        /// <summary>
        /// ak数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessAkCount")]
        public long? AccessAkCount{ get; set; }

        /// <summary>
        /// 角色数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessRoleCount")]
        public long? AccessRoleCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "AccessUserCount", this.AccessUserCount);
            this.SetParamSimple(map, prefix + "AccessAkCount", this.AccessAkCount);
            this.SetParamSimple(map, prefix + "AccessRoleCount", this.AccessRoleCount);
        }
    }
}

