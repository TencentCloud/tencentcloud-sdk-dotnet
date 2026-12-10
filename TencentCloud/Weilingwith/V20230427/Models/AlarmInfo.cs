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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class AlarmInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 工作空间id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public long? WorkspaceId{ get; set; }

        /// <summary>
        /// 告警ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 告警状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 告警时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long? Time{ get; set; }

        /// <summary>
        /// 告警业务类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 告警业务类型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeName")]
        public string TypeName{ get; set; }

        /// <summary>
        /// 子告警类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubType")]
        public string SubType{ get; set; }

        /// <summary>
        /// 子告警类型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubTypeName")]
        public string SubTypeName{ get; set; }

        /// <summary>
        /// 告警级别id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public long? Level{ get; set; }

        /// <summary>
        /// 告警级别名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelName")]
        public string LevelName{ get; set; }

        /// <summary>
        /// 上报应用appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// 设备wid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WID")]
        public string WID{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 空间位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Position")]
        public string Position{ get; set; }

        /// <summary>
        /// 上报图片
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportImg")]
        public ReportImg ReportImg{ get; set; }

        /// <summary>
        /// 告警描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandlePersonSet")]
        public HandlerPersonInfo[] HandlePersonSet{ get; set; }

        /// <summary>
        /// 处理记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleRecordSet")]
        public HandleRecordInfo[] HandleRecordSet{ get; set; }

        /// <summary>
        /// 扩展信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extend")]
        public string Extend{ get; set; }

        /// <summary>
        /// 应用扩展字段1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendOne")]
        public string ExtendOne{ get; set; }

        /// <summary>
        /// 应用扩展字段2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendTwo")]
        public string ExtendTwo{ get; set; }

        /// <summary>
        /// 应用透传字段,有效字段为x-json后的字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Echo")]
        public string Echo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "TypeName", this.TypeName);
            this.SetParamSimple(map, prefix + "SubType", this.SubType);
            this.SetParamSimple(map, prefix + "SubTypeName", this.SubTypeName);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "LevelName", this.LevelName);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "WID", this.WID);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "Position", this.Position);
            this.SetParamObj(map, prefix + "ReportImg.", this.ReportImg);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamArrayObj(map, prefix + "HandlePersonSet.", this.HandlePersonSet);
            this.SetParamArrayObj(map, prefix + "HandleRecordSet.", this.HandleRecordSet);
            this.SetParamSimple(map, prefix + "Extend", this.Extend);
            this.SetParamSimple(map, prefix + "ExtendOne", this.ExtendOne);
            this.SetParamSimple(map, prefix + "ExtendTwo", this.ExtendTwo);
            this.SetParamSimple(map, prefix + "Echo", this.Echo);
        }
    }
}

