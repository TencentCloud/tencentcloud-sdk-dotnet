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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class SpecItemInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规格ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecCode")]
        public string SpecCode{ get; set; }

        /// <summary>
        /// <p>PostgreSQL的版本编号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// <p>内核编号对应的完整版本名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// <p>CPU核数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public ulong? Cpu{ get; set; }

        /// <summary>
        /// <p>内存大小，单位：MB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public ulong? Memory{ get; set; }

        /// <summary>
        /// <p>该规格所支持最大存储容量，单位：GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStorage")]
        public ulong? MaxStorage{ get; set; }

        /// <summary>
        /// <p>该规格所支持最小存储容量，单位：GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinStorage")]
        public ulong? MinStorage{ get; set; }

        /// <summary>
        /// <p>该规格的预估QPS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qps")]
        public ulong? Qps{ get; set; }

        /// <summary>
        /// <p>【该字段废弃】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public ulong? Pid{ get; set; }

        /// <summary>
        /// <p>机器类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>PostgreSQL的主要版本编号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MajorVersion")]
        public string MajorVersion{ get; set; }

        /// <summary>
        /// <p>PostgreSQL的内核版本编号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KernelVersion")]
        public string KernelVersion{ get; set; }

        /// <summary>
        /// <p>是否支持TDE数据加密功能，0-不支持，1-支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportTDE")]
        public long? IsSupportTDE{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpecCode", this.SpecCode);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "MaxStorage", this.MaxStorage);
            this.SetParamSimple(map, prefix + "MinStorage", this.MinStorage);
            this.SetParamSimple(map, prefix + "Qps", this.Qps);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "MajorVersion", this.MajorVersion);
            this.SetParamSimple(map, prefix + "KernelVersion", this.KernelVersion);
            this.SetParamSimple(map, prefix + "IsSupportTDE", this.IsSupportTDE);
        }
    }
}

