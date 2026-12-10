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

namespace TencentCloud.Iotvideo.V20191126.Models
{
    using System.Collections.Generic;

    public class LogData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发生时间 UNIX时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Occurtime")]
        public ulong? Occurtime{ get; set; }

        /// <summary>
        /// 日志类型 1在线状态变更 2FP变更 3SP变更 4CO控制 5ST变更 6EV事件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public ulong? LogType{ get; set; }

        /// <summary>
        /// 物模型对象索引
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataObject")]
        public string DataObject{ get; set; }

        /// <summary>
        /// 物模型旧值  json串
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldValue")]
        public string OldValue{ get; set; }

        /// <summary>
        /// 物模型新值  json串
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewValue")]
        public string NewValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Occurtime", this.Occurtime);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "DataObject", this.DataObject);
            this.SetParamSimple(map, prefix + "OldValue", this.OldValue);
            this.SetParamSimple(map, prefix + "NewValue", this.NewValue);
        }
    }
}

