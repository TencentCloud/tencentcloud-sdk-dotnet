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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ClientSettingHost : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// host对应的数据库记录ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 主机名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 公网IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// 内网IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// 主机Quuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// 主机状态
        /// <li>OFFLINE: 离线  </li>
        /// <li>ONLINE: 在线</li>
        /// <li>SHUTDOWN: 已关机</li>
        /// <li>UNINSTALLED: 未防护</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// ins-sad143
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 地域信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionInfo")]
        public RegionInfo RegionInfo{ get; set; }

        /// <summary>
        /// 附加信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }

        /// <summary>
        /// <li>0: 关闭 </li>
        /// <li>1:  开启</li>
        /// <li>2: 开启中 </li>
        /// <li>3:  关闭中</li>
        /// <li>9: 未设置</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionStatus")]
        public ulong? FunctionStatus{ get; set; }

        /// <summary>
        /// 以下几个固定值需要前端特殊处理，其他失败原因可直接展示：
        /// 1. UNINSTALLED   -- 未安装
        /// 2. NEED_UPGRADE -- 需要升级
        /// 3. NOT_RUNNING -- 已关机
        /// 4. NO_PASSWORD -- 未开启密码登录，无法开启扫码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageDesc")]
        public string MessageDesc{ get; set; }

        /// <summary>
        /// 实例状态
        /// <li>RUNNING: 运行中</li>
        /// <li>STOPED: 已关机</li>
        /// <li>EXPIRED: 待回收</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamObj(map, prefix + "RegionInfo.", this.RegionInfo);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
            this.SetParamSimple(map, prefix + "FunctionStatus", this.FunctionStatus);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "MessageDesc", this.MessageDesc);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
        }
    }
}

