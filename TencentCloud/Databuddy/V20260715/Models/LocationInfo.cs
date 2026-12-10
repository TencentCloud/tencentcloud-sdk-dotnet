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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class LocationInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 存储位置名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationName")]
        public string LocationName{ get; set; }

        /// <summary>
        /// 存储位置URI
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationUri")]
        public string LocationUri{ get; set; }

        /// <summary>
        /// 存储位置描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// 存储位置属性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public KVPair[] Properties{ get; set; }

        /// <summary>
        /// 审计信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audit")]
        public Audit Audit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LocationName", this.LocationName);
            this.SetParamSimple(map, prefix + "LocationUri", this.LocationUri);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamObj(map, prefix + "Audit.", this.Audit);
        }
    }
}

