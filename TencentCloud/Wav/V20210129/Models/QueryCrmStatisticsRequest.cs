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

namespace TencentCloud.Wav.V20210129.Models
{
    using System.Collections.Generic;

    public class QueryCrmStatisticsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 查询开始时间， 单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public ulong? BeginTime{ get; set; }

        /// <summary>
        /// 查询结束时间， 单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// 用于分页查询的游标，字符串类型，由上一次调用返回，首次调用可不填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cursor")]
        public string Cursor{ get; set; }

        /// <summary>
        /// 返回的最大记录数，整型，最大值100，默认值50，超过最大值时取最大值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 请求的企业成员id，为空时默认全租户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SalesId")]
        public string SalesId{ get; set; }

        /// <summary>
        /// 请求的部门id，为空时默认全租户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgId")]
        public ulong? OrgId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Cursor", this.Cursor);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "SalesId", this.SalesId);
            this.SetParamSimple(map, prefix + "OrgId", this.OrgId);
        }
    }
}

