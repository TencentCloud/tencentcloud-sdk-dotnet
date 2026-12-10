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

namespace TencentCloud.Yunjing.V20180228.Models
{
    using System.Collections.Generic;

    public class UsualPlace : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 云镜客户端唯一标识UUID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// 国家 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryId")]
        public ulong? CountryId{ get; set; }

        /// <summary>
        /// 省份 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProvinceId")]
        public ulong? ProvinceId{ get; set; }

        /// <summary>
        /// 城市 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CityId")]
        public ulong? CityId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "CountryId", this.CountryId);
            this.SetParamSimple(map, prefix + "ProvinceId", this.ProvinceId);
            this.SetParamSimple(map, prefix + "CityId", this.CityId);
        }
    }
}

