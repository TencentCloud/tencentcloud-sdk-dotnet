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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class DescribeProcessListMongodbParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>线程的ID，用于筛选线程列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>线程的操作主机地址，用于筛选线程列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// <p>线程的操作数据库，用于筛选线程列表，如果是多个使用 &#39;,&#39; 分割。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Db")]
        public string Db{ get; set; }

        /// <summary>
        /// <p>命令过滤条件（本地扩展参数，非 v1 官方入参）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string Command{ get; set; }

        /// <summary>
        /// <p>线程的操作时长最小值，单位秒，用于筛选操作时长大于该值的线程列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long? Time{ get; set; }

        /// <summary>
        /// <p>命令类型，如果是多个使用 &#39;,&#39; 分割。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Db", this.Db);
            this.SetParamSimple(map, prefix + "Command", this.Command);
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

