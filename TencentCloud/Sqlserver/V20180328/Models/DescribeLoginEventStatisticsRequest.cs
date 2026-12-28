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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class DescribeLoginEventStatisticsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID，形如 mssql-xxxxxxxx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 账号名精确匹配；空=全部账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginName")]
        public string LoginName{ get; set; }

        /// <summary>
        /// 开始时间（北京时间，格式 YYYY-MM-DD HH:mm:ss）；空=最近 7 天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 结束时间（北京时间，格式 YYYY-MM-DD HH:mm:ss）；空=当前时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// PerLoginEventSet 分页页码，取值 [1, 100]，默认 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public ulong? PageIndex{ get; set; }

        /// <summary>
        /// PerLoginEventSet 每页大小，取值 [1, 200]，默认 20
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// PerLoginEventSet 排序列，当前仅支持 LoginName，默认 LoginName
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortColumn")]
        public string SortColumn{ get; set; }

        /// <summary>
        /// PerLoginEventSet 排序方向（asc-升序，desc-降序），默认 asc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortDirection")]
        public string SortDirection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "LoginName", this.LoginName);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "SortColumn", this.SortColumn);
            this.SetParamSimple(map, prefix + "SortDirection", this.SortDirection);
        }
    }
}

