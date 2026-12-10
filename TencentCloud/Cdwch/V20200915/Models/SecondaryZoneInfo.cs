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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class SecondaryZoneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 副可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryZone")]
        public string SecondaryZone{ get; set; }

        /// <summary>
        /// 可用区可用的子网id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondarySubnet")]
        public string SecondarySubnet{ get; set; }

        /// <summary>
        /// 可用区可用的子网可用ip的数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserIpNum")]
        public string UserIpNum{ get; set; }

        /// <summary>
        /// 可用区可用的子网可用ip的数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryUserSubnetIPNum")]
        public long? SecondaryUserSubnetIPNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecondaryZone", this.SecondaryZone);
            this.SetParamSimple(map, prefix + "SecondarySubnet", this.SecondarySubnet);
            this.SetParamSimple(map, prefix + "UserIpNum", this.UserIpNum);
            this.SetParamSimple(map, prefix + "SecondaryUserSubnetIPNum", this.SecondaryUserSubnetIPNum);
        }
    }
}

