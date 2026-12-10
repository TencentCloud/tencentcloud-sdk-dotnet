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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class DeviceUpdateStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 最后处理时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastProcessTime")]
        public ulong? LastProcessTime{ get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrMsg")]
        public string ErrMsg{ get; set; }

        /// <summary>
        /// 返回码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Retcode")]
        public long? Retcode{ get; set; }

        /// <summary>
        /// 目标更新版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstVersion")]
        public string DstVersion{ get; set; }

        /// <summary>
        /// 下载中状态时的下载进度
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Percent")]
        public ulong? Percent{ get; set; }

        /// <summary>
        /// 原版本号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriVersion")]
        public string OriVersion{ get; set; }

        /// <summary>
        /// 任务ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public ulong? TaskId{ get; set; }

        /// <summary>
        /// 固件类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FwType")]
        public string FwType{ get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryNum")]
        public ulong? RetryNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "LastProcessTime", this.LastProcessTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ErrMsg", this.ErrMsg);
            this.SetParamSimple(map, prefix + "Retcode", this.Retcode);
            this.SetParamSimple(map, prefix + "DstVersion", this.DstVersion);
            this.SetParamSimple(map, prefix + "Percent", this.Percent);
            this.SetParamSimple(map, prefix + "OriVersion", this.OriVersion);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "FwType", this.FwType);
            this.SetParamSimple(map, prefix + "RetryNum", this.RetryNum);
        }
    }
}

