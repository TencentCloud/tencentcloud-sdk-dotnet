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

    public class MachineDatabase : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>绑定IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindIp")]
        public string BindIp{ get; set; }

        /// <summary>
        /// <p>配置文件路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigPath")]
        public string ConfigPath{ get; set; }

        /// <summary>
        /// <p>数据路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataPath")]
        public string DataPath{ get; set; }

        /// <summary>
        /// <p>数据库ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// <p>首次采集时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public long? FirstTime{ get; set; }

        /// <summary>
        /// <p>所属分组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>是否新增</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public long? IsNew{ get; set; }

        /// <summary>
        /// <p>日志文件路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogPath")]
        public string LogPath{ get; set; }

        /// <summary>
        /// <p>主机基本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineInfo")]
        public MachineBaseInfo MachineInfo{ get; set; }

        /// <summary>
        /// <p>名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string Port{ get; set; }

        /// <summary>
        /// <p>协议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Proto")]
        public string Proto{ get; set; }

        /// <summary>
        /// <p>数据更新时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>运行用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// <p>版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BindIp", this.BindIp);
            this.SetParamSimple(map, prefix + "ConfigPath", this.ConfigPath);
            this.SetParamSimple(map, prefix + "DataPath", this.DataPath);
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "LogPath", this.LogPath);
            this.SetParamObj(map, prefix + "MachineInfo.", this.MachineInfo);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Proto", this.Proto);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "Version", this.Version);
        }
    }
}

