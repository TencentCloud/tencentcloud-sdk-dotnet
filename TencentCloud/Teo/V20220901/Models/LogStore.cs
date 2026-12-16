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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class LogStore : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>日志库所属站点 ID 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>日志库 ID 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreId")]
        public string LogStoreId{ get; set; }

        /// <summary>
        /// <p>日志类型。取值有：</p><ul><li>l7-access-logs ：七层访问日志；</li><li>web-attack ：托管规则日志。</li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// <p>数据区域。取值有：</p><ul><li>mainland ：中国大陆；</li><li>overseas ：全球（不含中国大陆）。</li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>日志库当前存储量，单位：<code>Byte</code> 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedStorageSize")]
        public long? UsedStorageSize{ get; set; }

        /// <summary>
        /// <p>日志库内日志留存时长，单位：天。取值有：</p><ul><li>31；</li><li>183；</li><li>365。</li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public long? RetentionDays{ get; set; }

        /// <summary>
        /// <p>日志库内日志来源明细列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSources")]
        public LogStoreDataSource[] DataSources{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "LogStoreId", this.LogStoreId);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "UsedStorageSize", this.UsedStorageSize);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
            this.SetParamArrayObj(map, prefix + "DataSources.", this.DataSources);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

