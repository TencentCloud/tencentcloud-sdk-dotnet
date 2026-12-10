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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class BackupLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>索引</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>索引开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexStartTime")]
        public long? IndexStartTime{ get; set; }

        /// <summary>
        /// <p>索引结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexEndTime")]
        public long? IndexEndTime{ get; set; }

        /// <summary>
        /// <p>备份后压缩的大小，单位M</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSize")]
        public long? BackupSize{ get; set; }

        /// <summary>
        /// <p>日志状态 0备份未完成， 1备份文件，2恢复中，3已恢复，4.已删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>恢复剩余的分钟数，分钟，需要前端转换</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreProcessRemindTime")]
        public long? RestoreProcessRemindTime{ get; set; }

        /// <summary>
        /// <p>恢复日志保留的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreRemindTime")]
        public long? RestoreRemindTime{ get; set; }

        /// <summary>
        /// <p>恢复索引大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreIndexSize")]
        public long? RestoreIndexSize{ get; set; }

        /// <summary>
        /// <p>恢复日志执行结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreEndTime")]
        public long? RestoreEndTime{ get; set; }

        /// <summary>
        /// <p>备份所属的appId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>备份所属的资产ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public ulong? AssetId{ get; set; }

        /// <summary>
        /// <p>账号昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>资产所属账号uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>实例类型</p><p>枚举值：</p><ul><li>cdb：  cdb</li><li>mariadb： mariadb</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "IndexStartTime", this.IndexStartTime);
            this.SetParamSimple(map, prefix + "IndexEndTime", this.IndexEndTime);
            this.SetParamSimple(map, prefix + "BackupSize", this.BackupSize);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RestoreProcessRemindTime", this.RestoreProcessRemindTime);
            this.SetParamSimple(map, prefix + "RestoreRemindTime", this.RestoreRemindTime);
            this.SetParamSimple(map, prefix + "RestoreIndexSize", this.RestoreIndexSize);
            this.SetParamSimple(map, prefix + "RestoreEndTime", this.RestoreEndTime);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
        }
    }
}

