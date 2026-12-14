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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class SearchCommandResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>命令输入的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// <p>用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>姓名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealName")]
        public string RealName{ get; set; }

        /// <summary>
        /// <p>资产ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>资产名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>资产公网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>资产内网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// <p>命令</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cmd")]
        public string Cmd{ get; set; }

        /// <summary>
        /// <p>命令执行情况，1--已放行，2--已阻断</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public ulong? Action{ get; set; }

        /// <summary>
        /// <p>命令所属的会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sid")]
        public string Sid{ get; set; }

        /// <summary>
        /// <p>命令执行时间相对于所属会话开始时间的偏移量，单位ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOffset")]
        public ulong? TimeOffset{ get; set; }

        /// <summary>
        /// <p>账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public string Account{ get; set; }

        /// <summary>
        /// <p>source ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromIp")]
        public string FromIp{ get; set; }

        /// <summary>
        /// <p>该命令所属会话的会话开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionTime")]
        public string SessionTime{ get; set; }

        /// <summary>
        /// <p>该命令所属会话的会话开始时间（使用SessionTime）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessTime")]
        public string SessTime{ get; set; }

        /// <summary>
        /// <p>复核时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfirmTime")]
        public string ConfirmTime{ get; set; }

        /// <summary>
        /// <p>部门id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserDepartmentId")]
        public string UserDepartmentId{ get; set; }

        /// <summary>
        /// <p>用户部门名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserDepartmentName")]
        public string UserDepartmentName{ get; set; }

        /// <summary>
        /// <p>设备部门id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceDepartmentId")]
        public string DeviceDepartmentId{ get; set; }

        /// <summary>
        /// <p>设备部门名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceDepartmentName")]
        public string DeviceDepartmentName{ get; set; }

        /// <summary>
        /// <p>会话大小</p><p>单位：Byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public ulong? Size{ get; set; }

        /// <summary>
        /// <p>签名值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignValue")]
        public string SignValue{ get; set; }

        /// <summary>
        /// <p>资产类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceKind")]
        public string DeviceKind{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "RealName", this.RealName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "Cmd", this.Cmd);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Sid", this.Sid);
            this.SetParamSimple(map, prefix + "TimeOffset", this.TimeOffset);
            this.SetParamSimple(map, prefix + "Account", this.Account);
            this.SetParamSimple(map, prefix + "FromIp", this.FromIp);
            this.SetParamSimple(map, prefix + "SessionTime", this.SessionTime);
            this.SetParamSimple(map, prefix + "SessTime", this.SessTime);
            this.SetParamSimple(map, prefix + "ConfirmTime", this.ConfirmTime);
            this.SetParamSimple(map, prefix + "UserDepartmentId", this.UserDepartmentId);
            this.SetParamSimple(map, prefix + "UserDepartmentName", this.UserDepartmentName);
            this.SetParamSimple(map, prefix + "DeviceDepartmentId", this.DeviceDepartmentId);
            this.SetParamSimple(map, prefix + "DeviceDepartmentName", this.DeviceDepartmentName);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "SignValue", this.SignValue);
            this.SetParamSimple(map, prefix + "DeviceKind", this.DeviceKind);
        }
    }
}

