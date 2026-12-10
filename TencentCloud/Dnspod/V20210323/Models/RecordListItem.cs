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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class RecordListItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 记录Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordId")]
        public ulong? RecordId{ get; set; }

        /// <summary>
        /// 记录值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// 记录状态，启用：ENABLE，暂停：DISABLE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedOn")]
        public string UpdatedOn{ get; set; }

        /// <summary>
        /// 主机名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 记录线路
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Line")]
        public string Line{ get; set; }

        /// <summary>
        /// 线路Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LineId")]
        public string LineId{ get; set; }

        /// <summary>
        /// 记录类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 记录权重，用于负载均衡记录
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public ulong? Weight{ get; set; }

        /// <summary>
        /// 记录监控状态，正常：OK，告警：WARN，宕机：DOWN，未设置监控或监控暂停则为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorStatus")]
        public string MonitorStatus{ get; set; }

        /// <summary>
        /// 记录备注说明
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 记录缓存时间，单位：秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTL")]
        public ulong? TTL{ get; set; }

        /// <summary>
        /// MX值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MX")]
        public ulong? MX{ get; set; }

        /// <summary>
        /// 是否是默认的ns记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultNS")]
        public bool? DefaultNS{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RecordId", this.RecordId);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "UpdatedOn", this.UpdatedOn);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Line", this.Line);
            this.SetParamSimple(map, prefix + "LineId", this.LineId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
            this.SetParamSimple(map, prefix + "MonitorStatus", this.MonitorStatus);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "TTL", this.TTL);
            this.SetParamSimple(map, prefix + "MX", this.MX);
            this.SetParamSimple(map, prefix + "DefaultNS", this.DefaultNS);
        }
    }
}

